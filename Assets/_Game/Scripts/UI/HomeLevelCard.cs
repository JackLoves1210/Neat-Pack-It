using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Thẻ một level trên trang chapter ở Home (Sticker Book): khoá / đang mở / đã thắng (kèm sao).
/// Bấm thẻ đã mở -> popup LevelInfo.
/// </summary>
public class HomeLevelCard : MonoBehaviour
{
    public Button button;
    public Image frame;
    public TMP_Text numberText;
    public TMP_Text titleText;
    public StarRow starRow;
    public GameObject lockIcon;

    [Header("Sprite theo trạng thái")]
    public Sprite lockedSprite;
    public Sprite currentSprite;
    public Sprite doneSprite;

    int levelIndex;

    void Awake()
    {
        button.onClick.AddListener(OnClick);
    }

    public void Setup(int index)
    {
        levelIndex = index;
        var lm = LevelManager.Ins;
        bool exists = index < lm.LevelCount;
        gameObject.SetActive(exists);
        if (!exists) return;

        int stars = DataManager.Ins.GetStars(index);
        bool unlocked = lm.IsUnlocked(index);
        bool done = stars > 0;

        frame.sprite = done ? doneSprite : unlocked ? currentSprite : lockedSprite;
        numberText.text = (index + 1).ToString();
        titleText.text = unlocked ? lm.GetInfo(index).title : "???";
        starRow.gameObject.SetActive(done);
        if (done) starRow.Set(stars);
        lockIcon.SetActive(!unlocked);
        button.interactable = unlocked;
    }

    void OnClick()
    {
        if (!LevelManager.Ins.IsUnlocked(levelIndex)) return;
        UIManager.Ins.OpenUI<PopupLevelInfo>().OnInitt(levelIndex);
    }
}
