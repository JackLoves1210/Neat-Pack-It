using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Vùng chạm toàn màn hình, là con ĐẦU TIÊN của prefab GamePlay (nằm dưới mọi nút HUD), Image trong suốt.
/// Đi qua EventSystem (InputSystemUIInputModule) nên chạm vào nút không lọt xuống gameplay, và chạy được
/// với Active Input Handling = Input System. Đổi toạ độ màn hình sang world rồi chuyển cho GameController.
/// </summary>
public class GameInput : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    public void OnPointerDown(PointerEventData e)
    {
        if (GameController.Ins != null) GameController.Ins.OnPointerDown(ToWorld(e.position));
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (GameController.Ins != null) GameController.Ins.OnPointerUp(ToWorld(e.position));
    }

    public void OnDrag(PointerEventData e)
    {
        if (GameController.Ins != null) GameController.Ins.OnDrag(ToWorld(e.position));
    }

    static Vector2 ToWorld(Vector2 screen)
    {
        var cam = Camera.main;
        return cam != null ? (Vector2)cam.ScreenToWorldPoint(screen) : screen;
    }
}
