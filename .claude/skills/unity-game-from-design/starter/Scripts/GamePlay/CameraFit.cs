using UnityEngine;

/// <summary>
/// Camera orthographic tự giãn để luôn thấy đủ vùng thiết kế (minHalfWidth x minHalfHeight, đơn vị world)
/// trên mọi tỉ lệ màn hình (20:9, 16:9, iPad 4:3). Mặc định 10.8 x 19.2 world = khung 1080x1920 với PPU 100.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    public float minHalfWidth = 5.4f;
    public float minHalfHeight = 9.6f;

    Camera cam;
    int lastW, lastH;

    void Awake()
    {
        cam = GetComponent<Camera>();
        Apply();
    }

    void Update()
    {
        if (Screen.width != lastW || Screen.height != lastH) Apply();
    }

    void Apply()
    {
        lastW = Screen.width;
        lastH = Screen.height;
        float aspect = lastH > 0 ? (float)lastW / lastH : 0.5625f;
        cam.orthographicSize = Mathf.Max(minHalfHeight, minHalfWidth / aspect);
    }
}
