using TMPro;
using UnityEngine.UI;

/// <summary>
/// Màn thắng. Thưởng và tiến trình đã được LevelManager.Win() lưu trước khi mở popup — popup chỉ hiển thị.
/// Nút Next: đóng popup -> nạp level kế.
/// </summary>
public class PopupWin : UICanvas
{
    public TMP_Text titleText;
    public TMP_Text rewardText;
    public Button btnNext;

    public override void Awake()
    {
        base.Awake();
        btnNext.onClick.AddListener(OnNext);
    }

    /// <summary>Gọi ngay sau OpenUI (Open chạy trước OnInitt nên mọi thứ hiển thị refresh ở đây).</summary>
    public void OnInitt(int levelIndex, int coin)
    {
        titleText.text = $"Level {levelIndex + 1}\nHOÀN THÀNH!";
        rewardText.text = coin > 0 ? "+" + coin : "";
    }

    void OnNext()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.LoadNextLevel();
    }
}
