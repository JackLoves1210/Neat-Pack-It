using TMPro;
using UnityEngine.UI;

/// <summary>Popup thông tin level (GDD 1: Home -> Level info popup -> Gameplay): tên, mô tả, sao tốt nhất, nút Play.</summary>
public class PopupLevelInfo : UICanvas
{
    public TMP_Text levelText;
    public TMP_Text titleText;
    public TMP_Text descText;
    public StarRow starRow;
    public Button btnPlay;
    public Button btnClose;

    int levelIndex;

    public override void Awake()
    {
        base.Awake();
        btnPlay.onClick.AddListener(OnPlay);
        btnClose.onClick.AddListener(CloseDirectly);
    }

    public void OnInitt(int index)
    {
        levelIndex = index;
        var info = LevelManager.Ins.GetInfo(index);
        levelText.text = "Level " + (index + 1);
        titleText.text = info.title;
        descText.text = info.description;
        int stars = DataManager.Ins.GetStars(index);
        starRow.gameObject.SetActive(stars > 0);
        if (stars > 0) starRow.Set(stars);
    }

    void OnPlay()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.PlayLevel(levelIndex);
    }
}
