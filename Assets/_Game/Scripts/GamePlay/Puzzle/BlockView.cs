using DG.Tweening;
using UnityEngine;

/// <summary>Hiển thị một block (món đồ). Vị trí/scale do PuzzleBoardView điều khiển; reset toàn bộ trong Setup.</summary>
public class BlockView : MonoBehaviour
{
    public SpriteRenderer sprite;

    public int Uid { get; private set; }
    public BlockDef Def { get; private set; }
    public float BaseScale { get; private set; } = 1f;

    public void Setup(int uid, BlockDef def, Sprite art, Vector2 footprint, int order)
    {
        Uid = uid;
        Def = def;
        transform.DOKill();
        transform.localRotation = Quaternion.identity;
        sprite.sprite = art;
        sprite.color = Color.white;
        sprite.sortingOrder = order;
        // Khớp bề ngang ô; nếu ảnh cao quá (>20% so với ô) thì co theo chiều cao — ảnh vẽ to (VD chai nước hoa) không tràn ô.
        Vector2 size = art != null ? (Vector2)art.bounds.size : Vector2.one;
        BaseScale = size.x > 0f && size.y > 0f ? Mathf.Min(footprint.x / size.x, footprint.y * 1.2f / size.y) : 1f;
        transform.localScale = Vector3.one * BaseScale;
        gameObject.name = $"Block#{uid}_{def.Id}";
        SetBadge(null);
    }

    public void SetOrder(int order)
    {
        sprite.sortingOrder = order;
        if (badge != null) badge.sortingOrder = order + 1;
    }

    // ---- Dấu hiệu món có tag (VD bông tuyết = món lạnh, chỉ vào ngăn lạnh), góc trên-phải ô của món ----
    SpriteRenderer badge;
    /// <summary>Cỡ dấu hiệu theo đơn vị world (không đổi theo cỡ món).</summary>
    const float BadgeWorldSize = 0.38f;

    /// <summary>art != null: hiện dấu hiệu ở góc trên-phải khung ô (footprint, world); null = ẩn.</summary>
    public void SetBadge(Sprite art, Vector2 footprint = default)
    {
        if (art == null)
        {
            if (badge != null) badge.gameObject.SetActive(false);
            return;
        }
        if (badge == null)
        {
            var go = new GameObject("tag-badge");
            go.transform.SetParent(transform, false);
            badge = go.AddComponent<SpriteRenderer>();
        }
        badge.gameObject.SetActive(true);
        badge.sprite = art;
        badge.sortingOrder = sprite.sortingOrder + 1;
        float inv = BaseScale > 0f ? 1f / BaseScale : 1f;
        float s = BadgeWorldSize / Mathf.Max(art.bounds.size.x, art.bounds.size.y);
        badge.transform.localScale = Vector3.one * s * inv;
        // Góc trên-phải khung ô, lùi vào nửa cỡ dấu hiệu (toạ độ local = world / BaseScale)
        float h = BadgeWorldSize * 0.5f;
        badge.transform.localPosition = new Vector3((footprint.x * 0.5f - h) * inv, (footprint.y * 0.5f - h) * inv, 0f);
    }

    public Tween MoveTo(Vector3 pos, float duration)
    {
        transform.DOKill();
        transform.localRotation = Quaternion.identity;
        transform.DOScale(BaseScale, duration);
        return transform.DOMove(pos, duration).SetEase(Ease.OutQuad);
    }

    /// <summary>Nhún khi chạm chỗ (GDD 2.2).</summary>
    public void Land()
    {
        transform.DOKill(true);
        transform.localScale = Vector3.one * BaseScale;
        transform.DOPunchScale(new Vector3(0.08f, -0.08f, 0f) * BaseScale, 0.25f, 6, 0.6f);
    }

    public void PopIn()
    {
        transform.DOKill();
        transform.localScale = Vector3.zero;
        transform.DOScale(BaseScale, 0.3f).SetEase(Ease.OutBack);
    }

    void OnDisable() => transform.DOKill();
}
