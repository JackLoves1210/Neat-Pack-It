using UnityEngine;

/// <summary>
/// Camera orthographic tự giãn để luôn thấy đủ vùng thiết kế (minHalfWidth x minHalfHeight, đơn vị world)
/// trên mọi tỉ lệ màn hình (20:9, 16:9, iPad 4:3). Mặc định 10.8 x 19.2 world = khung 1080x1920 với PPU 100.
///
/// Focus (theo level): <see cref="Focus"/> zoom vào vùng nội dung (hộp + khay) cho vừa vùng chơi —
/// phần màn hình giữa HUD trên và nút dưới (insetTop/insetBottom, tỉ lệ viewport). Thường chỉ zoom vào và kẹp để không
/// lộ ngoài khung nền; nội dung cao/rộng hơn vùng chơi (khay to) thì zoom ra tới maxZoomOut, khi đó nền phải được giãn
/// phủ khung nhìn (<see cref="PuzzleBoardView.CoverView"/>). <see cref="ClearFocus"/> trả về khung thiết kế.
/// UI là Screen Space Overlay nên không bị ảnh hưởng.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    public float minHalfWidth = 5.4f;
    public float minHalfHeight = 9.6f;

    [Header("Focus level (tỉ lệ viewport)")]
    [Tooltip("Phần trên bị HUD che")]
    public float insetTop = 0.135f;   // HUD gọn: tên level tới ~212 px, Skip/Hint (sát mép) tới ~285 px (khung 1920)
    [Tooltip("Phần dưới bị nút/booster che")]
    public float insetBottom = 0.03f;   // không có nút dưới, chỉ chừa lề
    public float insetSide = 0.025f;
    [Tooltip("Zoom tối đa so với khung thiết kế")]
    public float maxZoom = 1.4f;
    [Tooltip("Zoom ra tối đa so với khung thiết kế, khi nội dung không vừa vùng chơi")]
    public float maxZoomOut = 1.3f;

    Camera cam;
    int lastW, lastH;
    Vector3 homePos;
    bool hasFocus;
    Bounds focus;
    float gameplayLift;

    void Awake()
    {
        cam = GetComponent<Camera>();
        homePos = transform.position;
        Apply();
    }

    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH) Apply();
    }

    public void Focus(Bounds content, float lift = 0f)
    {
        focus = content;
        gameplayLift = lift;
        hasFocus = true;
        Apply();
    }

    public void ClearFocus()
    {
        hasFocus = false;
        Apply();
    }

    /// <summary>Cỡ camera ở khung thiết kế (chưa zoom vào level).</summary>
    public float HomeSize => BaseSize;
    /// <summary>Vị trí camera ở khung thiết kế.</summary>
    public Vector3 HomePosition => homePos;

    float Aspect => lastH > 0 ? (float)lastW / lastH : 0.5625f;

    float BaseSize => Mathf.Max(minHalfHeight, minHalfWidth / Aspect);

    void Apply()
    {
        if (cam == null) cam = GetComponent<Camera>();
        lastW = Screen.width;
        lastH = Screen.height;
        float baseSize = BaseSize;
        if (!hasFocus)
        {
            cam.orthographicSize = baseSize;
            transform.position = homePos;
            return;
        }

        float aspect = Aspect;
        float fh = 1f - insetTop - insetBottom;
        float fw = 1f - 2f * insetSide;
        float size = Mathf.Max(focus.size.y / (2f * fh), focus.size.x / (2f * fw * aspect));
        size = Mathf.Clamp(size, baseSize / maxZoom, baseSize * Mathf.Max(1f, maxZoomOut));

        // Tâm nội dung rơi vào tâm vùng chơi (lệch xuống vì HUD trên dày hơn)
        float playCenterVp = insetBottom + fh * 0.5f;            // 0..1
        float y = focus.center.y + (0.5f - playCenterVp - gameplayLift) * 2f * size;
        float x = focus.center.x;

        // Không lộ ngoài khung nền thiết kế (zoom ra thì nền được giãn theo khung nhìn, không cần kẹp)
        if (size <= baseSize)
        {
            float halfW = size * aspect, maxX = Mathf.Max(0f, minHalfWidth - halfW), maxY = Mathf.Max(0f, minHalfHeight - size);
            x = Mathf.Clamp(x, homePos.x - maxX, homePos.x + maxX);
            y = Mathf.Clamp(y, homePos.y - maxY, homePos.y + maxY);
        }
        else x = homePos.x;

        cam.orthographicSize = size;
        transform.position = new Vector3(x, y, homePos.z);
    }
}
