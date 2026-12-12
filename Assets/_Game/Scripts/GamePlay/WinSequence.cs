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
///   ẩn HUD -> đồ trang trí khi thắng (LevelArtSO.winDecor) bay vào chỗ trống quanh hộp -> nút máy ảnh hiện ra, chờ
///   người chơi bấm -> khung ngắm -> chụp vùng khung (render camera, không dính UI) -> chớp trắng -> PopupWin.
/// Ảnh tĩnh (Photo) dùng để lưu Sticker Book; ô ảnh của PopupWin hiện LiveTexture: camera phụ render realtime đúng vùng
/// chụp, chạy tới khi Cleanup() (level mới / về Home).
/// Art trang trí không kèm vị trí: tự xếp sát quanh hộp, không đè hộp/lưới, không ra ngoài khung camera.
/// Mọi object tạo ra được dọn trong Cleanup() (gọi khi bắt đầu level mới / tắt scene).
/// </summary>
public class WinSequence : MonoBehaviour
{
    [Header("Art")]
    [Tooltip("4 góc lấy nét giữa khung ngắm (ui_screenshot_1_cropped)")]
    public Sprite focusSprite;
    [Tooltip("Nền nút chụp (nút xanh chung)")]
    public Sprite shutterButtonSprite;
    [Tooltip("Icon máy ảnh trên nút chụp")]
    public Sprite shutterIconSprite;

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
    public int decorSortingOrder = -70;
    [Tooltip("Lề quanh hộp khi chụp (world)")]
    public float photoMargin = 0.45f;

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
    Canvas overlay;
    RectTransform shutter;
    bool shot;

    #region Luồng

    public IEnumerator Play(PuzzleBoardView board, LevelArtSO art, float photoAspect, string stageId)
    {
        var cam = Camera.main;
        HideHud();
        yield return new WaitForSeconds(hudFade + 0.05f);

        Bounds frame = board.ContentBounds(false);
        float duration = SpawnDecor(board, art, frame, cam);
        if (duration > 0f) yield return new WaitForSeconds(duration + decorHold);

        // Chờ người chơi bấm nút máy ảnh (không tự chụp khi đồ trang trí vừa bay xong).
        if (!AutoShoot)
        {
            ShowShutter();
            yield return new WaitUntil(() => shot || AutoShoot);
            HideShutter();
        }

        Rect photoWorld = PhotoRect(frame, photoAspect, cam);
        ShowViewfinder(photoWorld, cam);
        yield return new WaitForSeconds(viewfinderHold);

        ReleasePhoto();
        Photo = Capture(cam, photoWorld);
        SavePhoto(Photo, stageId);
        StartLive(cam, photoWorld);
        HideViewfinder();
        yield return Flash();
    }

    /// <summary>Bấm nút chụp (nút trên màn hoặc công cụ kiểm gọi).</summary>
    public void Shoot() => shot = true;

    public void Cleanup()
    {
        HideShutter();
        StopLive();
        foreach (var go in spawned)
        {
            if (go == null) continue;
            go.transform.DOKill();
            var sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.DOKill();
            Destroy(go);
        }
        spawned.Clear();
        if (overlay != null)
        {
            foreach (var g in overlay.GetComponentsInChildren<Graphic>(true)) g.DOKill();
            Destroy(overlay.gameObject);
            overlay = null;
        }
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

    #endregion

    #region Trang trí

    /// <summary>Xếp + cho từng món bay vào. Trả về thời gian tới lúc món cuối hiện xong.</summary>
    float SpawnDecor(PuzzleBoardView board, LevelArtSO art, Bounds frame, Camera cam)
    {
        if (art == null || art.winDecor == null || art.winDecor.Length == 0 || cam == null) return 0f;

        // Cùng tỉ lệ pixel -> world với hộp (art vẽ chung một cỡ), kẹp theo kích thước ô.
        float k = art.container != null && art.container.bounds.size.x > 0f
            ? art.containerWidth / art.container.bounds.size.x
            : 0.5f;
        float maxSide = board.CellSize * decorMaxCells;

        float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
        Vector2 c = cam.transform.position;
        var view = Rect.MinMaxRect(c.x - halfW + 0.15f, c.y - halfH + 0.15f, c.x + halfW - 0.15f, c.y + halfH - 0.15f);
        var block = Rect.MinMaxRect(frame.min.x - 0.05f, frame.min.y - 0.05f, frame.max.x + 0.05f, frame.max.y + 0.05f);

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
        foreach (var it in items)
        {
            Vector2 size = it.size;
            for (int attempt = 0; attempt < 3; attempt++, size *= 0.8f)
            {
                if (TryPlace(size, view, block, placed, out var r)) { placed.Add((it.sprite, r)); break; }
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

    /// <summary>Chọn chỗ sát hộp nhất, không đè hộp/món khác, ưu tiên tản đều.</summary>
    static bool TryPlace(Vector2 size, Rect view, Rect block, List<(Sprite sprite, Rect rect)> placed, out Rect best)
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
            float score = Gap(r, block) - 0.15f * spread;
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
    Rect PhotoRect(Bounds frame, float aspect, Camera cam)
    {
        float w = frame.size.x + photoMargin * 2f, h = frame.size.y + photoMargin * 2f;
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

    Canvas Overlay()
    {
        if (overlay != null) return overlay;
        var go = new GameObject("WinOverlay", typeof(RectTransform));
        overlay = go.AddComponent<Canvas>();
        overlay.renderMode = RenderMode.ScreenSpaceOverlay;
        overlay.sortingOrder = 500;   // trên HUD và popup (chớp trắng phủ cả popup đang hiện)
        go.AddComponent<GraphicRaycaster>();   // cho nút chụp nhận chạm
        return overlay;
    }

    /// <summary>Image neo tại điểm anchor (tỉ lệ trong cha), lệch offset pixel. anchorMin != anchorMax thì giãn theo cha.</summary>
    static Image NewImage(string name, Transform parent, Sprite sprite, Color color, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 offset, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = offset;
        rt.sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.color = color;
        img.raycastTarget = false;
        return img;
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

    #region Nút chụp

    /// <summary>Nút máy ảnh xanh ở đáy màn (dưới bàn), nảy vào rồi nhấp nhô chờ bấm. Overlay không có CanvasScaler: cỡ theo pixel.</summary>
    void ShowShutter()
    {
        shot = false;
        HideShutter();
        float f = Mathf.Min(Screen.width / 1080f, Screen.height / 1920f);
        Vector2 size = shutterButtonSprite != null ? shutterButtonSprite.rect.size * 0.8f * f : new Vector2(300f, 150f) * f;
        var bottom = new Vector2(0.5f, 0f);
        var bg = NewImage("Shutter", Overlay().transform, shutterButtonSprite,
            shutterButtonSprite != null ? Color.white : new Color(0.55f, 0.75f, 0.45f), bottom, bottom,
            new Vector2(0f, Screen.height * 0.045f + size.y * 0.5f), size);
        bg.raycastTarget = true;
        shutter = bg.rectTransform;
        if (shutterIconSprite != null)
        {
            var icon = NewImage("icon", shutter, shutterIconSprite, Color.white, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(0f, size.y * 0.05f), Vector2.zero);
            float ih = size.y * 0.55f;
            icon.rectTransform.sizeDelta = new Vector2(ih * shutterIconSprite.rect.width / shutterIconSprite.rect.height, ih);
        }
        var btn = bg.gameObject.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.onClick.AddListener(() =>
        {
            if (shot) return;
            CoreServices.UIAudio.Play(UISound.Click);
            Shoot();
        });

        shutter.localScale = Vector3.zero;
        shutter.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        shutter.DOScale(1.06f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetDelay(0.5f);
    }

    void HideShutter()
    {
        if (shutter == null) return;
        shutter.DOKill();
        Destroy(shutter.gameObject);
        shutter = null;
    }

    #endregion

    RectTransform viewfinder;

    /// <summary>Khung ngắm neo theo toạ độ viewport của vùng chụp: đúng chỗ ở mọi độ phân giải.</summary>
    void ShowViewfinder(Rect world, Camera cam)
    {
        if (cam == null) return;
        Vector2 vMin = cam.WorldToViewportPoint(world.min), vMax = cam.WorldToViewportPoint(world.max);
        var root = new GameObject("Viewfinder", typeof(RectTransform)).GetComponent<RectTransform>();
        root.SetParent(Overlay().transform, false);
        root.anchorMin = vMin;
        root.anchorMax = vMax;
        root.pivot = new Vector2(0.5f, 0.5f);
        root.anchoredPosition = Vector2.zero;
        root.sizeDelta = Vector2.zero;
        viewfinder = root;
        var group = root.gameObject.AddComponent<CanvasGroup>();

        Rect r = ToScreen(world, cam);
        float minSide = Mathf.Min(r.width, r.height);
        float thick = Mathf.Max(3f, Screen.height * 0.004f);
        float len = minSide * 0.12f;
        var white = new Color(1f, 1f, 1f, 0.95f);

        // Ô sáng phủ vùng chụp
        NewImage("tint", root, null, new Color(1f, 1f, 1f, 0.22f), Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

        // 4 góc chữ L
        foreach (var ax in new[] { 0f, 1f })
        foreach (var ay in new[] { 0f, 1f })
        {
            var a = new Vector2(ax, ay);
            float sx = ax > 0f ? -1f : 1f, sy = ay > 0f ? -1f : 1f;   // hướng vào trong
            NewImage("corner_h", root, null, white, a, a, new Vector2(sx * len * 0.5f, sy * thick * 0.5f), new Vector2(len, thick));
            NewImage("corner_v", root, null, white, a, a, new Vector2(sx * thick * 0.5f, sy * len * 0.5f), new Vector2(thick, len));
        }

        // Dấu lấy nét giữa khung + dấu cộng lệch phải
        var mid = new Vector2(0.5f, 0.5f);
        float focus = minSide * 0.2f;
        if (focusSprite != null) NewImage("focus", root, focusSprite, white, mid, mid, Vector2.zero, new Vector2(focus, focus));
        Vector2 plus = new Vector2(focus * 0.75f, focus * 0.15f);
        float pl = focus * 0.22f;
        NewImage("plus_h", root, null, white, mid, mid, plus, new Vector2(pl, thick * 0.8f));
        NewImage("plus_v", root, null, white, mid, mid, plus, new Vector2(thick * 0.8f, pl));

        group.alpha = 0f;
        group.DOFade(1f, 0.2f).SetTarget(root);
        root.localScale = Vector3.one * 1.08f;
        root.DOScale(1f, 0.3f).SetEase(Ease.OutCubic);
    }

    void HideViewfinder()
    {
        if (viewfinder == null) return;
        DOTween.Kill(viewfinder);
        viewfinder.DOKill();
        Destroy(viewfinder.gameObject);
        viewfinder = null;
    }

    IEnumerator Flash()
    {
        var flash = NewImage("Flash", Overlay().transform, null, new Color(1f, 1f, 1f, 0f), Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero);
        flash.DOFade(1f, flashIn);
        yield return new WaitForSeconds(flashIn);
        flash.DOFade(0f, flashOut).SetEase(Ease.OutSine)
            .OnComplete(() => { if (flash != null) Destroy(flash.gameObject); });
    }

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

    /// <summary>Lưu ảnh cho Sticker Book (GDD: StageWins/&lt;stage&gt;.png). Lỗi ghi file thì bỏ qua.</summary>
    static void SavePhoto(Texture2D tex, string stageId)
    {
        if (tex == null || string.IsNullOrEmpty(stageId)) return;
        try
        {
            string dir = Path.Combine(Application.persistentDataPath, "StageWins");
            Directory.CreateDirectory(dir);
            File.WriteAllBytes(Path.Combine(dir, stageId + ".png"), tex.EncodeToPNG());
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Không lưu được ảnh thắng: {e.Message}");
        }
    }

    #endregion
}
