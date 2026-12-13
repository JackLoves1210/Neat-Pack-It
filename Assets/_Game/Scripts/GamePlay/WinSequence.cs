using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

/// <summary>
/// Màn thắng trước popup (Design/ref/win_sequence/WIN_SEQUENCE.md):
///   ẩn HUD -> camera lia về hộp -> đồ trang trí khi thắng (LevelArtSO.winDecor) bay vào chỗ trống quanh hộp -> nút máy ảnh hiện ra, chờ
///   người chơi bấm (UICanvas WinOverlay) -> khung ngắm -> chụp vùng khung (render camera, không dính UI) -> chớp trắng -> PopupWin.
/// Ảnh tĩnh (Photo) dùng để lưu Sticker Book; ô ảnh của PopupWin hiện LiveTexture: camera phụ render realtime đúng vùng
/// chụp, chạy tới khi Cleanup() (level mới / về Home).
/// Art trang trí không kèm vị trí: tự xếp sát quanh hộp, không đè hộp/lưới, không ra ngoài khung camera.
/// Mọi object tạo ra được dọn trong Cleanup() (gọi khi bắt đầu level mới / tắt scene).
/// </summary>
public class WinSequence : MonoBehaviour
{
    [Header("Thời gian (s)")]
    public float hudFade = 0.2f;
    public float decorStagger = 0.08f;
    public float decorPop = 0.35f;
    public float decorHold = 0.35f;
    public float viewfinderHold = 0.45f;
    public float flashIn = 0.08f;
    public float flashOut = 0.35f;

    [Header("Xếp trang trí")]
    [Tooltip("Cạnh dài tối đa của một món trang trí, tính theo số ô")]
    public float decorMaxCells = 2.2f;
    [Tooltip("Món trang trí được lấn vào mép hộp bao nhiêu (world) để ôm sát hộp")]
    public float decorTuck = 0.22f;
    [Tooltip("Bề rộng vành đồ trang trí quanh hộp, tính theo số ô. Ảnh chụp ôm hộp + vành này, đồ xếp gọn trong ảnh")]
    public float decorRingCells = 1.5f;
    [Tooltip("Món trang trí được phóng to tối đa bao nhiêu lần để lấp chỗ của nó")]
    public float decorGrow = 1.6f;
    [Tooltip("Vành đồ trang trí tối thiểu, tính theo bề ngang hộp (hộp to so với ô thì vành theo hộp)")]
    public float decorRingBox = 0.38f;
    [Tooltip("Cạnh dài tối đa của một món, tính theo bề ngang hộp (decorMaxCells không còn dùng)")]
    public float decorMaxBox = 0.33f;
    [Tooltip("Cạnh dài tối thiểu mong muốn của một món, tính theo bề ngang hộp (món nhỏ được phóng tới cỡ này nếu chỗ đủ rộng)")]
    public float decorMinBox = 0.18f;
    public int decorSortingOrder = -70;
    [Tooltip("Order của món nằm phía dưới hộp: đè lên hộp (trên lớp mép trước 40, dưới FX 50)")]
    public int decorFrontSortingOrder = 45;
    [Tooltip("Món dài/mảnh (kéo, ruy băng) được nới cỡ tối thiểu thêm tối đa bấy nhiêu lần, theo căn tỉ lệ dài/rộng")]
    public float decorThinBoost = 2f;
    [Tooltip("Khoảng hở (world) giữa món phía dưới và mặt trước/nơ của hộp: món không đè lên mặt trước hộp")]
    public float decorFrontGap = 0.08f;
    [Tooltip("Hộp chiếm ít nhất bấy nhiêu bề ngang màn hình lúc thắng (camera không lùi xa hơn); đồ trang trí co lại cho vừa")]
    public float camBoxMinView = 0.52f;
    [Tooltip("Lề quanh hộp khi chụp (world)")]
    public float photoMargin = 0.45f;
    [Tooltip("Góc nghiêng tối đa (độ) của món trang trí; mỗi món nghiêng trái/phải xen kẽ. 0 = để thẳng")]
    public float decorTilt = 12f;

    [Header("Camera lúc thắng")]
    [Tooltip("Thời gian camera lia về hộp (s). 0 = không lia")]
    public float camFocusTime = 0.5f;
    [Tooltip("Bề ngang khung nhìn so với bề ngang hộp (chừa chỗ cho đồ trang trí hai bên)")]
    public float camWidthScale = 1.5f;
    [Tooltip("Bề cao khung nhìn so với bề cao hộp (chừa chỗ cho đồ trang trí và nút chụp)")]
    public float camHeightScale = 3.0f;
    [Tooltip("Tâm hộp nằm ở độ cao này của màn hình (0 = đáy, 1 = đỉnh)")]
    public float camBoxViewportY = 0.58f;

    /// <summary>Ảnh vừa chụp (giữ tới level sau để PopupWin hiển thị).</summary>
    public Texture2D Photo { get; private set; }

    /// <summary>Hình realtime của vùng chụp (camera phụ render vào), null khi không có màn thắng.</summary>
    public RenderTexture LiveTexture { get; private set; }

    [Tooltip("Chiều cao (px) của RenderTexture realtime cho ô ảnh PopupWin")]
    public int liveHeight = 900;

    Camera liveCam;

    /// <summary>Bot / công cụ kiểm: bỏ qua bước chờ bấm nút chụp.</summary>
    public static bool AutoShoot;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => AutoShoot = false;

    readonly List<GameObject> spawned = new List<GameObject>();
    WinOverlay overlay;
    bool shot;
    Camera movedCam;
    Vector3 camHomePos;
    float camHomeSize;

    #region Luồng

    public IEnumerator Play(PuzzleBoardView board, LevelArtSO art, float photoAspect, string stageId)
    {
        var cam = Camera.main;
        HideHud();
        yield return new WaitForSeconds(hudFade + 0.05f);

        Bounds frame = board.ContentBounds(false);
        float ring = Mathf.Max(board.CellSize * decorRingCells, frame.size.x * decorRingBox);
        float focusTime = FocusCamera(cam, frame, PhotoSize(frame, photoAspect, ring), board);
        if (focusTime > 0f) yield return new WaitForSeconds(focusTime);
        Rect photoWorld = PhotoRect(frame, photoAspect, cam, ring);
        float duration = SpawnDecor(board, art, frame, cam, photoWorld);
        if (duration > 0f) yield return new WaitForSeconds(duration + decorHold);

        // Chờ người chơi bấm nút máy ảnh (không tự chụp khi đồ trang trí vừa bay xong).
        var ui = Overlay();
        if (!AutoShoot && ui != null)
        {
            shot = false;
            ui.ShowShutter(Shoot);
            yield return new WaitUntil(() => shot || AutoShoot);
            ui.HideShutter();
        }

        if (ui != null && cam != null)
            ui.ShowViewfinder(cam.WorldToViewportPoint(photoWorld.min), cam.WorldToViewportPoint(photoWorld.max));
        yield return new WaitForSeconds(viewfinderHold);

        ReleasePhoto();
        Photo = Capture(cam, photoWorld);
        WinPhotoStore.Save(Photo, stageId);
        StartLive(cam, photoWorld);
        if (ui != null)
        {
            ui.HideViewfinder();
            yield return ui.Flash(flashIn, flashOut);
        }
    }

    /// <summary>Bấm nút chụp (nút trên màn hoặc công cụ kiểm gọi).</summary>
    public void Shoot()
    {
        if (!shot) SoundManager.Play(SFXType.Shutter);
        shot = true;
    }

    public void Cleanup()
    {
        StopLive();
        RestoreCamera();
        foreach (var go in spawned)
        {
            if (go == null) continue;
            go.transform.DOKill();
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.DOKill();
            Destroy(go);
        }
        spawned.Clear();
        // UI màn thắng là UICanvas (WinOverlay): đóng qua UIManager, không huỷ. Lúc tắt scene UIManager có thể đã mất.
        if (overlay != null && overlay.gameObject.activeSelf && UIManager.Ins != null) overlay.CloseDirectly();
        overlay = null;
        ReleasePhoto();
    }

    void ReleasePhoto()
    {
        if (Photo != null) Destroy(Photo);
        Photo = null;
    }

    void OnDisable() => Cleanup();

    static void HideHud()
    {
        if (UIManager.Ins == null || !UIManager.Ins.IsOpened<GamePlay>()) return;
        UIManager.Ins.GetUI<GamePlay>().HideForWin(0.2f);
    }

    /// <summary>
    /// Lia + zoom camera về hộp: hộp nằm giữa theo chiều ngang, hơi cao hơn tâm màn để chừa chỗ cho nút chụp.
    /// Chỉ zoom vào và kẹp trong vùng nền phủ (khung thiết kế) nên không lộ mép nền. Trả về thời gian lia.
    /// </summary>
    float FocusCamera(Camera cam, Bounds frame, Vector2 photo, PuzzleBoardView board)
    {
        if (cam == null || !cam.orthographic || camFocusTime <= 0f) return 0f;
        RestoreCamera();
        float curSize = cam.orthographicSize, aspect = cam.aspect;
        Vector3 curPos = cam.transform.position;
        // Khung nhìn phải chứa trọn khung ảnh (hộp + vành đồ trang trí): đủ ngang, và đủ cao phía trên nút chụp.
        // Hộp to thì camera lùi ra (nền được giãn theo cho kín), hộp nhỏ thì zoom vào như cũ.
        float size = Mathf.Max(frame.size.x * camWidthScale / (2f * aspect), frame.size.y * camHeightScale * 0.5f);
        float fitW = photo.x * 0.5f / 0.95f / aspect;
        float fitH = photo.y * 0.5f / (2f * Mathf.Min(1f - camBoxViewportY, camBoxViewportY - 0.14f) * 0.96f);
        size = Mathf.Max(Mathf.Min(size, curSize), fitW, fitH);
        size = Mathf.Clamp(size, curSize * 0.6f, curSize * 1.8f);
        // Hộp là nhân vật chính: không lùi xa tới mức hộp hẹp hơn camBoxMinView bề ngang màn (nhưng vẫn đủ cao cho hộp).
        if (camBoxMinView > 0f)
            size = Mathf.Max(Mathf.Min(size, frame.size.x / (2f * aspect * camBoxMinView)), frame.size.y * 0.5f / 0.8f);
        float x = frame.center.x;
        float y = frame.center.y - (camBoxViewportY - 0.5f) * 2f * size;
        // Vùng nền chắc chắn phủ: khung thiết kế (CameraFit, tâm gốc toạ độ) gộp với khung nhìn hiện tại.
        float curHalfW = curSize * aspect;
        var cover = Rect.MinMaxRect(curPos.x - curHalfW, curPos.y - curSize, curPos.x + curHalfW, curPos.y + curSize);
        var fit = cam.GetComponent<CameraFit>();
        if (fit != null)
            cover = Rect.MinMaxRect(Mathf.Min(cover.xMin, -fit.minHalfWidth), Mathf.Min(cover.yMin, -fit.minHalfHeight),
                Mathf.Max(cover.xMax, fit.minHalfWidth), Mathf.Max(cover.yMax, fit.minHalfHeight));
        float halfW = size * aspect;
        if (size <= curSize)   // lùi ra thì nền tự giãn (CoverView), không cần kẹp trong vùng nền
        {
            x = Mathf.Clamp(x, Mathf.Min(cover.xMin + halfW, cover.center.x), Mathf.Max(cover.xMax - halfW, cover.center.x));
            y = Mathf.Clamp(y, Mathf.Min(cover.yMin + size, cover.center.y), Mathf.Max(cover.yMax - size, cover.center.y));
        }
        var target = new Vector3(x, y, curPos.z);
        if (Mathf.Approximately(size, curSize) && (target - curPos).sqrMagnitude < 0.0001f) return 0f;

        movedCam = cam;
        camHomePos = curPos;
        camHomeSize = curSize;
        var tween = cam.DOOrthoSize(size, camFocusTime).SetEase(Ease.InOutSine).SetTarget(cam);
        if (size > curSize && board != null) tween.OnUpdate(() => board.CoverView(cam));   // lùi ra: nền giãn theo, không lộ mép
        cam.transform.DOMove(target, camFocusTime).SetEase(Ease.InOutSine);
        return camFocusTime;
    }

    /// <summary>Trả camera về chỗ trước khi lia (level mới sẽ tự Focus lại sau đó).</summary>
    void RestoreCamera()
    {
        if (movedCam == null) return;
        DOTween.Kill(movedCam);
        movedCam.transform.DOKill();
        movedCam.orthographicSize = camHomeSize;
        movedCam.transform.position = camHomePos;
        movedCam = null;
    }

    #endregion

    #region Trang trí

    /// <summary>Xếp + cho từng món bay vào. Trả về thời gian tới lúc món cuối hiện xong.</summary>
    float SpawnDecor(PuzzleBoardView board, LevelArtSO art, Bounds frame, Camera cam, Rect photo)
    {
        if (art == null || art.winDecor == null || art.winDecor.Length == 0 || cam == null) return 0f;

        // Cùng tỉ lệ pixel -> world với hộp (art vẽ chung một cỡ), kẹp theo kích thước ô.
        float k = art.container != null && art.container.bounds.size.x > 0f
            ? art.containerWidth / art.container.bounds.size.x
            : 0.5f;
        k *= art.winDecorScale > 0f ? art.winDecorScale : 1f;
        float boxW = frame.size.x;
        float maxSide = boxW * decorMaxBox;   // món chính tối đa ~1/3 bề ngang hộp
        // Nhiều món (≥8) thì co đều cả bộ thay vì phóng to từng món.
        int nDecor = 0;
        foreach (var d in art.winDecor) if (d != null) nDecor++;
        float minSide = Mathf.Min(boxW * decorMinBox * Mathf.Min(1f, 9f / Mathf.Max(1, nDecor)), maxSide);

        float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
        Vector2 c = cam.transform.position;
        // Vùng được bày đồ = khung ảnh (cắt theo khung nhìn), chừa mép để món nghiêng vẫn nằm trong ảnh.
        const float edge = 0.12f;
        var area = Rect.MinMaxRect(Mathf.Max(photo.xMin, c.x - halfW) + edge, Mathf.Max(photo.yMin, c.y - halfH) + edge,
            Mathf.Min(photo.xMax, c.x + halfW) - edge, Mathf.Min(photo.yMax, c.y + halfH) - edge);
        // Món được lấn nhẹ vào mép hộp (nằm dưới hộp, ló ra từ sau) để ôm sát hộp.
        // Món phía dưới chừa khe với mặt trước/nơ của hộp (không đè lên hộp).
        var block = Rect.MinMaxRect(frame.min.x + decorTuck, frame.min.y - decorFrontGap,
            frame.max.x - decorTuck, frame.max.y - decorTuck);

        var items = new List<(Sprite sprite, Vector2 size)>();
        foreach (var s in art.winDecor)
        {
            if (s == null) continue;
            Vector2 size = (Vector2)s.bounds.size * k;
            float longest = Mathf.Max(size.x, size.y);
            if (longest > maxSide) size *= maxSide / longest;
            items.Add((s, size));
        }

        // Rải đều các món trên một đường vòng quanh hộp (giữa mép hộp và mép ảnh), bắt đầu ở góc trên-trái,
        // mỗi món co lại vừa khoảng trống chỗ nó nằm: không dồn một phía, không chồng nhau, không ra ngoài ảnh.
        var slots = DecorSlots(area, block, items.Count);
        // Món dài nhất chọn trước, mỗi món lấy chỗ còn trống cho nó cỡ lớn nhất (món ngang vào dải trên/dưới, món đứng vào hai bên).
        items.Sort((a, b) => Mathf.Max(b.size.x, b.size.y).CompareTo(Mathf.Max(a.size.x, a.size.y)));
        var placed = new List<(Sprite sprite, Rect rect)>();
        foreach (var (sprite, baseSize) in items)
        {
            if (slots.Count == 0) break;
            // Món nhỏ được phóng tới ít nhất minSide; món mảnh (kéo, ruy băng) cần dài hơn mới trông cùng cỡ.
            float longest = Mathf.Max(baseSize.x, baseSize.y), thin = longest / Mathf.Max(0.01f, Mathf.Min(baseSize.x, baseSize.y));
            float want = Mathf.Min(maxSide, minSide * Mathf.Clamp(Mathf.Sqrt(thin), 1f, decorThinBoost));
            float grow = Mathf.Max(decorGrow, want / longest);
            int best = -1; float bestScale = -1f;
            for (int j = 0; j < slots.Count; j++)
            {
                var half = slots[j].half;
                // Vừa chỗ: chỗ rộng thì phóng to (tối đa grow lần, không quá maxSide), chỗ hẹp thì thu nhỏ.
                float sc = Mathf.Min(grow, 2f * half.x * 0.85f / baseSize.x, 2f * half.y * 0.85f / baseSize.y, maxSide / longest);
                if (sc > bestScale + 0.001f) { bestScale = sc; best = j; }
            }
            var pos = slots[best].pos;
            slots.RemoveAt(best);
            Vector2 size = baseSize * bestScale;
            if (size.x < 0.25f || size.y < 0.25f) continue;   // chỗ quá chật: bỏ món còn hơn vẽ tí hon
            placed.Add((sprite, new Rect(pos - size * 0.5f, size)));
        }

        // Hiện lần lượt theo chiều kim đồng hồ quanh hộp, bắt đầu từ trên-trái.
        Vector2 fc = frame.center;
        placed.Sort((a, b) => Sweep(a.rect.center - fc).CompareTo(Sweep(b.rect.center - fc)));

        float t = 0f;
        for (int i = 0; i < placed.Count; i++)
        {
            var (sprite, r) = placed[i];
            var go = new GameObject("WinDecor_" + sprite.name);
            go.transform.SetParent(board.transform, false);
            go.transform.position = r.center;
            // Nghiêng trái/phải xen kẽ, độ nghiêng 50–100% decorTilt (đổi theo thứ tự món, không ngẫu nhiên để ảnh chụp ổn định)
            float tilt = decorTilt * (0.5f + 0.5f * Mathf.Repeat(i * 0.37f, 1f)) * (i % 2 == 0 ? 1f : -1f);
            go.transform.rotation = Quaternion.Euler(0f, 0f, tilt);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            // Món phía dưới hộp đứng "trước" hộp: đè lên hộp; các món khác nằm sau hộp.
            sr.sortingOrder = r.center.y < block.yMin ? decorFrontSortingOrder : decorSortingOrder;
            Vector2 s = sprite.bounds.size;
            Vector3 target = new Vector3(r.width / s.x, r.height / s.y, 1f);
            go.transform.localScale = Vector3.zero;
            sr.color = new Color(1f, 1f, 1f, 0f);
            float delay = i * decorStagger;
            go.transform.DOScale(target, decorPop).SetEase(Ease.OutBack).SetDelay(delay);
            sr.DOFade(1f, decorPop * 0.6f).SetDelay(delay);
            // Tiếng "pốp" luân phiên 3 cao độ, phát đúng lúc món bắt đầu nảy vào.
            SFXType pop = SFXType.DecorPop1 + (i % 3);
            DOVirtual.DelayedCall(delay, () => SoundManager.Play(pop)).SetTarget(go.transform);
            spawned.Add(go);
            t = delay + decorPop;
        }
        return t;
    }

    /// <summary>Góc từ trên-trái đi theo chiều kim đồng hồ (0..360).</summary>
    static float Sweep(Vector2 d)
    {
        float a = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;   // 0 = phải, 90 = trên
        return Mathf.Repeat(135f - a, 360f);
    }

    /// <summary>
    /// Chỗ đặt <paramref name="count"/> món trên đường vòng giữa hộp và mép vùng bày (chạy theo chiều kim đồng hồ từ góc trên-trái).
    /// Mỗi chỗ có tâm và nửa cỡ lớn nhất: không lấn vào hộp, không ra ngoài vùng, không đụng chỗ bên cạnh.
    /// </summary>
    static List<(Vector2 pos, Vector2 half)> DecorSlots(Rect area, Rect block, int count)
    {
        var result = new List<(Vector2, Vector2)>();
        if (count <= 0) return result;
        float gl = Mathf.Max(0f, block.xMin - area.xMin), gr = Mathf.Max(0f, area.xMax - block.xMax);
        float gb = Mathf.Max(0f, block.yMin - area.yMin), gt = Mathf.Max(0f, area.yMax - block.yMax);
        var track = Rect.MinMaxRect(area.xMin + gl * 0.5f, area.yMin + gb * 0.5f, area.xMax - gr * 0.5f, area.yMax - gt * 0.5f);
        // Dải nào rộng (xa hộp) thì nhận nhiều món hơn: chiều dài mỗi cạnh của đường vòng được nhân với bề sâu dải đó,
        // rồi chia đều theo chiều dài "có trọng số". Dải mỏng (trên/dưới khi hộp cao) ít món nên món không bị bóp nhỏ.
        float maxDepth = Mathf.Max(0.01f, Mathf.Max(Mathf.Max(gt, gb), Mathf.Max(gl, gr)));
        float[] len = { track.width, track.height, track.width, track.height };
        float[] wgt = { gt / maxDepth, gr / maxDepth, gb / maxDepth, gl / maxDepth };
        float per = 0f;
        for (int k = 0; k < 4; k++) per += len[k] * Mathf.Max(0.05f, wgt[k]);
        float spacing = per / count;
        var pts = new List<Vector2>(count);
        for (int i = 0; i < count; i++)
        {
            float d = i * spacing;
            int side = 0;
            while (side < 3 && d >= len[side] * Mathf.Max(0.05f, wgt[side])) { d -= len[side] * Mathf.Max(0.05f, wgt[side]); side++; }
            d /= Mathf.Max(0.05f, wgt[side]);
            d = Mathf.Min(d, len[side]);
            pts.Add(side == 0 ? new Vector2(track.xMin + d, track.yMax)
                : side == 1 ? new Vector2(track.xMax, track.yMax - d)
                : side == 2 ? new Vector2(track.xMax - d, track.yMin)
                : new Vector2(track.xMin, track.yMin + d));
        }
        for (int i = 0; i < count; i++)
        {
            Vector2 p = pts[i];
            // Nửa khoảng cách thật tới món kế bên (chừa khe giữa các món kề nhau).
            float along = count == 1 ? 99f
                : 0.42f * Mathf.Min(Vector2.Distance(p, pts[(i + 1) % count]), Vector2.Distance(p, pts[(i + count - 1) % count]));

            // Trong vùng bày; dọc đường vòng không quá nửa khoảng cách tới món kế bên.
            float hx = Mathf.Min(p.x - area.xMin, area.xMax - p.x, along);
            float hy = Mathf.Min(p.y - area.yMin, area.yMax - p.y, along);
            // Không lấn vào hộp: ở dải trên/dưới thì giới hạn chiều cao, ở dải trái/phải thì giới hạn chiều ngang
            // (ở góc nằm ngoài hộp cả hai phía, chọn cách cho món to hơn).
            float byY = p.y >= block.yMax ? p.y - block.yMax : p.y <= block.yMin ? block.yMin - p.y : -1f;
            float byX = p.x <= block.xMin ? block.xMin - p.x : p.x >= block.xMax ? p.x - block.xMax : -1f;
            Vector2 half;
            if (byX < 0f && byY < 0f) half = new Vector2(Mathf.Min(hx, 0.3f), Mathf.Min(hy, 0.3f));   // vùng bày quá hẹp
            else if (byX < 0f) half = new Vector2(hx, Mathf.Min(hy, byY));
            else if (byY < 0f) half = new Vector2(Mathf.Min(hx, byX), hy);
            else
            {
                var a1 = new Vector2(hx, Mathf.Min(hy, byY));
                var a2 = new Vector2(Mathf.Min(hx, byX), hy);
                half = a1.x * a1.y >= a2.x * a2.y ? a1 : a2;
            }
            result.Add((p, half));
        }
        return result;
    }

    #endregion

    #region Khung ngắm + chụp

    /// <summary>Vùng chụp: hộp + lề, nới theo tỉ lệ khung ảnh trong popup, kẹp trong khung camera.</summary>
    /// <summary>Cỡ khung ảnh: hộp + vành <paramref name="ring"/> mỗi phía, nới theo tỉ lệ khung ảnh trong popup.</summary>
    Vector2 PhotoSize(Bounds frame, float aspect, float ring)
    {
        float pad = Mathf.Max(photoMargin, ring);
        float w = frame.size.x + pad * 2f, h = frame.size.y + pad * 2f;
        if (aspect > 0f)
        {
            if (w / h < aspect) w = h * aspect;
            else h = w / aspect;
        }
        return new Vector2(w, h);
    }

    Rect PhotoRect(Bounds frame, float aspect, Camera cam, float ring = 0f)
    {
        var size = PhotoSize(frame, aspect, ring);
        float w = size.x, h = size.y;
        if (cam != null)
        {
            float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
            float s = Mathf.Min(1f, 2f * halfW / w, 2f * halfH / h);
            w *= s;
            h *= s;
            Vector2 c = frame.center, cc = cam.transform.position;
            c.x = Mathf.Clamp(c.x, cc.x - halfW + w * 0.5f, cc.x + halfW - w * 0.5f);
            c.y = Mathf.Clamp(c.y, cc.y - halfH + h * 0.5f, cc.y + halfH - h * 0.5f);
            return new Rect(c.x - w * 0.5f, c.y - h * 0.5f, w, h);
        }
        return new Rect(frame.center.x - w * 0.5f, frame.center.y - h * 0.5f, w, h);
    }

    static Rect ToScreen(Rect world, Camera cam)
    {
        Vector2 a = cam.WorldToScreenPoint(world.min), b = cam.WorldToScreenPoint(world.max);
        return Rect.MinMaxRect(a.x, a.y, b.x, b.y);
    }

    /// <summary>Mở lớp UI màn thắng (Resources/UICanvases/WinOverlay.prefab, do Build Game dựng). Thiếu prefab thì bỏ qua phần UI.</summary>
    WinOverlay Overlay()
    {
        if (overlay != null) return overlay;
        if (UIManager.Ins == null) return null;
        if (Resources.Load<WinOverlay>("UICanvases/WinOverlay") == null)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Thiếu prefab UICanvases/WinOverlay: chạy Build Game để dựng. Màn thắng bỏ qua nút chụp.");
            return null;
        }
        overlay = UIManager.Ins.OpenUI<WinOverlay>();
        return overlay;
    }

    #region Hình realtime

    /// <summary>Camera phụ chép thiết lập camera chính, khung đúng vùng chụp, render liên tục vào LiveTexture.</summary>
    void StartLive(Camera cam, Rect world)
    {
        StopLive();
        if (cam == null || world.height <= 0f) return;
        int h = Mathf.Max(64, liveHeight);
        int w = Mathf.Max(64, Mathf.RoundToInt(h * world.width / world.height));
        LiveTexture = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "WinLive" };
        LiveTexture.Create();

        var go = new GameObject("WinLiveCamera");
        liveCam = go.AddComponent<Camera>();
        liveCam.CopyFrom(cam);
        liveCam.orthographic = true;
        liveCam.orthographicSize = world.height * 0.5f;
        liveCam.targetTexture = LiveTexture;
        liveCam.depth = cam.depth - 1;
        go.transform.SetPositionAndRotation(new Vector3(world.center.x, world.center.y, cam.transform.position.z),
            cam.transform.rotation);
    }

    void StopLive()
    {
        if (liveCam != null)
        {
            liveCam.targetTexture = null;
            Destroy(liveCam.gameObject);
            liveCam = null;
        }
        if (LiveTexture != null)
        {
            LiveTexture.Release();
            Destroy(LiveTexture);
            LiveTexture = null;
        }
    }

    #endregion

    /// <summary>Render camera vào RenderTexture rồi cắt vùng chụp: không dính UI Overlay, chạy cả khi Unity ở nền.</summary>
    static Texture2D Capture(Camera cam, Rect world)
    {
        if (cam == null) return null;
        int sw = Mathf.Max(1, cam.pixelWidth), sh = Mathf.Max(1, cam.pixelHeight);
        Rect r = ToScreen(world, cam);
        int x = Mathf.Clamp(Mathf.RoundToInt(r.xMin), 0, sw - 1), y = Mathf.Clamp(Mathf.RoundToInt(r.yMin), 0, sh - 1);
        int w = Mathf.Clamp(Mathf.RoundToInt(r.width), 1, sw - x), h = Mathf.Clamp(Mathf.RoundToInt(r.height), 1, sh - y);

        var rt = RenderTexture.GetTemporary(sw, sh, 24, RenderTextureFormat.ARGB32);
        var request = new RenderPipeline.StandardRequest { destination = rt };
        if (RenderPipeline.SupportsRenderRequest(cam, request)) RenderPipeline.SubmitRenderRequest(cam, request);
        else
        {
            var prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = prev;
        }

        var active = RenderTexture.active;
        RenderTexture.active = rt;
        var tex = new Texture2D(w, h, TextureFormat.RGB24, false) { name = "WinPhoto", wrapMode = TextureWrapMode.Clamp };
        tex.ReadPixels(new Rect(x, y, w, h), 0, 0);
        tex.Apply();
        RenderTexture.active = active;
        RenderTexture.ReleaseTemporary(rt);
        return tex;
    }

    #endregion
}
