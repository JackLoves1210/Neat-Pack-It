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
    public int decorSortingOrder = -70;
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
        float focusTime = FocusCamera(cam, frame);
        if (focusTime > 0f) yield return new WaitForSeconds(focusTime);
        Rect photoWorld = PhotoRect(frame, photoAspect, cam, board.CellSize * decorRingCells);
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
    float FocusCamera(Camera cam, Bounds frame)
    {
        if (cam == null || !cam.orthographic || camFocusTime <= 0f) return 0f;
        RestoreCamera();
        float curSize = cam.orthographicSize, aspect = cam.aspect;
        Vector3 curPos = cam.transform.position;
        float size = Mathf.Max(frame.size.x * camWidthScale / (2f * aspect), frame.size.y * camHeightScale * 0.5f);
        size = Mathf.Clamp(size, curSize * 0.6f, curSize);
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
        x = Mathf.Clamp(x, Mathf.Min(cover.xMin + halfW, cover.center.x), Mathf.Max(cover.xMax - halfW, cover.center.x));
        y = Mathf.Clamp(y, Mathf.Min(cover.yMin + size, cover.center.y), Mathf.Max(cover.yMax - size, cover.center.y));
        var target = new Vector3(x, y, curPos.z);
        if (Mathf.Approximately(size, curSize) && (target - curPos).sqrMagnitude < 0.0001f) return 0f;

        movedCam = cam;
        camHomePos = curPos;
        camHomeSize = curSize;
        cam.DOOrthoSize(size, camFocusTime).SetEase(Ease.InOutSine).SetTarget(cam);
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
        // Đồ nằm trong vành giữa hộp và mép ảnh (được lấn vào hộp decorTuck), nên không to hơn vành đó.
        float ring = Mathf.Min(frame.min.x - photo.xMin, photo.xMax - frame.max.x, frame.min.y - photo.yMin, photo.yMax - frame.max.y);
        ring = Mathf.Max(ring, board.CellSize * 0.8f);
        float maxSide = Mathf.Min(board.CellSize * decorMaxCells, (ring + decorTuck) * 1.6f);

        float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
        Vector2 c = cam.transform.position;
        var view = Rect.MinMaxRect(c.x - halfW + 0.15f, c.y - halfH + 0.15f, c.x + halfW - 0.15f, c.y + halfH - 0.15f);
        // Món được lấn nhẹ vào mép hộp (nằm dưới hộp, ló ra từ sau) để ôm sát hộp.
        var block = Rect.MinMaxRect(frame.min.x + decorTuck, frame.min.y + decorTuck, frame.max.x - decorTuck, frame.max.y - decorTuck);

        var items = new List<(Sprite sprite, Vector2 size)>();
        foreach (var s in art.winDecor)
        {
            if (s == null) continue;
            Vector2 size = (Vector2)s.bounds.size * k;
            float longest = Mathf.Max(size.x, size.y);
            if (longest > maxSide) size *= maxSide / longest;
            items.Add((s, size));
        }
        items.Sort((a, b) => (b.size.x * b.size.y).CompareTo(a.size.x * a.size.y));   // món to xếp trước

        var placed = new List<(Sprite sprite, Rect rect)>();
        // Mỗi món có một điểm neo trên chu vi hộp, rải đều theo tỉ lệ vàng (món to không dồn một phía) -> đồ bao quanh hộp.
        for (int n = 0; n < items.Count; n++)
        {
            var it = items[n];
            Vector2 size = it.size;
            float frac = Mathf.Repeat(0.08f + n * 0.618034f, 1f);
            for (int attempt = 0; attempt < 4; attempt++, size *= 0.82f)
            {
                Vector2 anchor = PerimeterPoint(block, frac, size);
                // Xếp gọn trong khung ảnh (ôm sát hộp như ảnh bày đồ), nên ảnh chụp lấy được hết đồ trang trí.
                const float edge = 0.08f;   // món nghiêng vẫn nằm trong ảnh
                var area = Rect.MinMaxRect(Mathf.Max(photo.xMin, view.xMin) + edge, Mathf.Max(photo.yMin, view.yMin) + edge,
                    Mathf.Min(photo.xMax, view.xMax) - edge, Mathf.Min(photo.yMax, view.yMax) - edge);
                if (TryPlace(size, area, block, placed, anchor, out var r)) { placed.Add((it.sprite, r)); break; }
            }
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
            sr.sortingOrder = decorSortingOrder;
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

    /// <summary>Chọn chỗ gần điểm neo và sát hộp nhất, không đè hộp/món khác, ưu tiên tản đều.</summary>
    /// <summary>Điểm trên chu vi hộp (nới ra nửa cỡ món), frac 0..1 đi theo chiều kim đồng hồ từ góc trên-trái.</summary>
    static Vector2 PerimeterPoint(Rect block, float frac, Vector2 size)
    {
        var r = Rect.MinMaxRect(block.xMin - size.x * 0.5f, block.yMin - size.y * 0.5f, block.xMax + size.x * 0.5f, block.yMax + size.y * 0.5f);
        float d = frac * 2f * (r.width + r.height);
        if (d < r.width) return new Vector2(r.xMin + d, r.yMax);
        d -= r.width;
        if (d < r.height) return new Vector2(r.xMax, r.yMax - d);
        d -= r.height;
        if (d < r.width) return new Vector2(r.xMax - d, r.yMin);
        d -= r.width;
        return new Vector2(r.xMin, r.yMin + d);
    }

    static bool TryPlace(Vector2 size, Rect view, Rect block, List<(Sprite sprite, Rect rect)> placed, Vector2 anchor, out Rect best)
    {
        best = default;
        float bestScore = float.MaxValue;
        const float step = 0.2f;
        for (float x = view.xMin + size.x * 0.5f; x <= view.xMax - size.x * 0.5f; x += step)
        for (float y = view.yMin + size.y * 0.5f; y <= view.yMax - size.y * 0.5f; y += step)
        {
            var r = new Rect(x - size.x * 0.5f, y - size.y * 0.5f, size.x, size.y);
            if (r.Overlaps(block)) continue;
            bool clash = false;
            float spread = 2f;
            foreach (var p in placed)
            {
                if (OverlapArea(r, p.rect) > 0.12f * Mathf.Min(r.width * r.height, p.rect.width * p.rect.height))
                {
                    clash = true;
                    break;
                }
                spread = Mathf.Min(spread, Vector2.Distance(r.center, p.rect.center));
            }
            if (clash) continue;
            float score = 0.6f * Vector2.Distance(r.center, anchor) + 1.2f * Gap(r, block) - 0.1f * spread;
            if (score < bestScore) { bestScore = score; best = r; }
        }
        return bestScore < float.MaxValue;
    }

    static float OverlapArea(Rect a, Rect b)
    {
        float w = Mathf.Min(a.xMax, b.xMax) - Mathf.Max(a.xMin, b.xMin);
        float h = Mathf.Min(a.yMax, b.yMax) - Mathf.Max(a.yMin, b.yMin);
        return w > 0f && h > 0f ? w * h : 0f;
    }

    static float Gap(Rect a, Rect b)
    {
        float dx = Mathf.Max(0f, Mathf.Max(b.xMin - a.xMax, a.xMin - b.xMax));
        float dy = Mathf.Max(0f, Mathf.Max(b.yMin - a.yMax, a.yMin - b.yMax));
        return Mathf.Sqrt(dx * dx + dy * dy);
    }

    #endregion

    #region Khung ngắm + chụp

    /// <summary>Vùng chụp: hộp + lề, nới theo tỉ lệ khung ảnh trong popup, kẹp trong khung camera.</summary>
    Rect PhotoRect(Bounds frame, float aspect, Camera cam, float ring = 0f)
    {
        float pad = Mathf.Max(photoMargin, ring);
        float w = frame.size.x + pad * 2f, h = frame.size.y + pad * 2f;
        if (aspect > 0f)
        {
            if (w / h < aspect) w = h * aspect;
            else h = w / aspect;
        }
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
