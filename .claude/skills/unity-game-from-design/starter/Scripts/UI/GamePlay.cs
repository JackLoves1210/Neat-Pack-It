using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD chính (màn nền, không tính là popup nên không khoá input gameplay).
/// Thanh trên: Level, coin, nút cài đặt. Góc dưới: nút WIN / LOSE / RESET chỉ hiện ở Editor & Development build.
/// Thêm phần HUD riêng của game (số lượt, thời gian, booster...) ở đây + builder.
/// </summary>
public class GamePlay : UICanvas
{
    public override bool CountsAsOverlay => false;

    public TMP_Text levelText;
    public TMP_Text coinText;
    public Button btnSetting;

    [Header("Cheat")]
    public GameObject cheatGroup;
    public Button btnCheatWin;
    public Button btnCheatLose;
    public Button btnCheatReset;

    public override void Awake()
    {
        base.Awake();
        btnSetting.onClick.AddListener(() => UIManager.Ins.OpenUI<PopupSetting>());
        btnCheatWin.onClick.AddListener(() => { if (LevelManager.Ins != null) LevelManager.Ins.Win(); });
        btnCheatLose.onClick.AddListener(() => { if (LevelManager.Ins != null) LevelManager.Ins.Lose("cheat"); });
        btnCheatReset.onClick.AddListener(CheatReset);
    }

    void OnEnable()
    {
        LevelManager.LevelStarted += OnLevelStarted;
        if (DataManager.Ins != null) DataManager.Ins.OnCoinChanged += OnCoinChanged;
    }

    void OnDisable()
    {
        LevelManager.LevelStarted -= OnLevelStarted;
        if (DataManager.Ins != null) DataManager.Ins.OnCoinChanged -= OnCoinChanged;
    }

    public override void Open()
    {
        base.Open();
        cheatGroup.SetActive(LevelManager.CheatEnabled);
        Refresh();
    }

    void OnLevelStarted(int levelIndex) => Refresh();

    void OnCoinChanged(int total) => coinText.text = total.ToString();

    void Refresh()
    {
        if (LevelManager.Ins != null) levelText.text = "Level " + LevelManager.Ins.LevelNumber;
        if (DataManager.Ins != null) coinText.text = DataManager.Ins.Coin.ToString();
    }

    void CheatReset()
    {
        if (!LevelManager.CheatEnabled || DataManager.Ins == null) return;
        DataManager.Ins.ResetAll();
        LevelManager.Ins.CheatJumpToLevel(0);
    }
}
