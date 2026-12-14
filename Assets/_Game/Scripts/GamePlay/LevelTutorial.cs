using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Hướng dẫn chơi ở Level 1 (lần đầu, tới khi thắng), 3 bước, mỗi bước kèm một hộp chữ ở chỗ tên level (dưới thanh thời gian):
///   1. Ghép: bàn tay kéo một món lên món kia (gợi ý nước ghép đầu tiên của lời giải).
///   2. Ghép xong: bàn tay kéo món lên vali (nước đặt đầu tiên của lời giải).
///   3. Đặt xong: tắt bàn tay, hộp chữ nhắc mang hết đồ lên vali; hộp tự ẩn khi người chơi nhặt món tiếp hoặc sau vài giây.
/// Người chơi chạm bàn thì bàn tay tắt (như Hint); thả tay ra, bàn rảnh thì hiện lại. Cả level ẩn HUD và dừng đồng hồ.
/// Thắng Level 1 thì lưu PlayerData.tutorialDone.
/// </summary>
public class LevelTutorial : MonoBehaviour
{
    [Tooltip("Bàn tay chỉ (ngón trỏ chỉ thẳng lên, xem PuzzleBoardView.HintHandTip).")]
    public Sprite handSprite;
    [Tooltip("Nền hộp chữ (ảnh panel vẽ tay, cắt 9 mảnh lúc chạy).")]
    public Sprite boxSprite;
    [Tooltip("Thứ tự chơi của level có hướng dẫn (0 = Level 1).")]
    public int levelIndex = 0;
    public string combineText = "Drag one item onto another to combine them!";
    public string placeText = "Now drag it into the suitcase!";
    public string finishText = "Great! Pack all the items into the suitcase!";
    [Tooltip("Chờ sau khi thả tay rồi mới hiện lại bàn tay (giây).")]
    public float delay = 0.4f;
    [Tooltip("Hộp chữ bước cuối tự ẩn sau (giây).")]
    public float finishHideAfter = 4f;
    [Tooltip("Dời tâm hộp chữ so với tâm tên level (px khung 1080x1920); âm = xuống dưới.")]
    public float boxOffsetY = -35f;
    [Tooltip("Cỡ hộp chữ (px khung 1080x1920): hẹp hơn khoảng giữa nút Skip và Hint.")]
    public Vector2 boxSize = new Vector2(760f, 140f);

    enum Step { Off, Combine, Place, Finish }

    Step step;
    bool hudOff, hudApplied;
    float idleSince = -1f;
    PuzzleBoardView watched;

    RectTransform box;
    TMP_Text boxText;
    Sprite slicedBox;
    string boxShown;

    void OnEnable() => LevelManager.LevelStarted += OnLevelStarted;

    void OnDisable()
    {
        LevelManager.LevelStarted -= OnLevelStarted;
        Watch(null);
        HideBox(true);
    }

    void OnLevelStarted(int index)
    {
        var data = DataManager.Ins != null ? DataManager.Ins.playerData : null;
        step = index == levelIndex && data != null && !data.tutorialDone ? Step.Combine : Step.Off;
        idleSince = -1f;
        HideBox(true);
        // Lần đầu chơi Level 1: ẩn HUD + dừng đồng hồ cả level (tới khi thắng / rời level), áp ở Update
        // để không phụ thuộc thứ tự với GamePlay.OnLevelStarted (cái đó hiện lại HUD).
        hudOff = step != Step.Off;
        hudApplied = false;
    }

    /// <summary>Theo dõi sự kiện của bàn đang chơi (bàn nằm trong scene level, đổi mỗi level).</summary>
    void Watch(PuzzleBoardView board)
    {
        if (watched == board) return;
        if (watched != null)
        {
            watched.OnWin -= OnWin; watched.OnMerged -= OnMerged;
            watched.OnPlaced -= OnPlaced; watched.OnPicked -= OnPicked;
        }
        watched = board;
        if (watched != null)
        {
            watched.OnWin += OnWin; watched.OnMerged += OnMerged;
            watched.OnPlaced += OnPlaced; watched.OnPicked += OnPicked;
        }
    }

    void OnMerged()
    {
        if (step == Step.Combine) { step = Step.Place; idleSince = -1f; }
    }

    void OnPlaced()
    {
        if (step != Step.Place) return;
        step = Step.Finish;
        if (watched != null) watched.HideHint();
        ShowBox(finishText);
        DOVirtual.DelayedCall(finishHideAfter, () => { if (step == Step.Finish) End(); }).SetTarget(this);
    }

    void OnPicked()
    {
        if (step == Step.Finish) End();
    }

    void OnWin()
    {
        hudOff = false;   // đồng hồ đứng yên tới lúc thắng -> 3 sao
        if (step == Step.Off) return;
        End();
        var data = DataManager.Ins != null ? DataManager.Ins.playerData : null;
        if (data != null) { data.tutorialDone = true; DataManager.Ins.SaveData(); }
    }

    void End()
    {
        step = Step.Off;
        DOTween.Kill(this);
        HideBox(false);
        if (watched != null) watched.HideHint();
    }

    void Update()
    {
        if (hudOff) KeepHudOff();
        if (step == Step.Off || step == Step.Finish) return;
        var gc = GameController.Ins;
        var lm = LevelManager.Ins;
        if (gc == null || lm == null || lm.PlayingIndex != levelIndex) { End(); return; }
        if (gc.Board == null) return;
        Watch(gc.Board);
        var board = gc.Board;
        if (!gc.CanUseHelper || board.IsHolding || GameCoreBindings.IsInputLocked) { idleSince = -1f; return; }
        if (board.HasHint) return;

        if (idleSince < 0f) { idleSince = Time.unscaledTime; return; }
        if (Time.unscaledTime - idleSince < delay) return;
        idleSince = -1f;

        var plan = gc.FindPlan();
        if (plan == null || plan.Count == 0) return;
        var want = step == Step.Combine ? PuzzleSolver.MoveKind.Combine : PuzzleSolver.MoveKind.Place;
        var m = plan[0];
        foreach (var x in plan) if (x.Kind == want) { m = x; break; }
        board.ShowHint(m, handSprite);
        ShowBox(step == Step.Combine ? combineText : placeText);
    }

    void KeepHudOff()
    {
        var gc = GameController.Ins;
        var lm = LevelManager.Ins;
        if (gc == null || lm == null || lm.PlayingIndex != levelIndex) { hudOff = false; return; }
        gc.ClockPaused = true;
        if (hudApplied) return;
        var ui = UIManager.Ins != null ? UIManager.Ins.GetUI<GamePlay>() : null;
        if (ui == null) return;
        ui.SetHudVisible(false);
        hudApplied = true;
    }

    #region Hộp chữ

    void ShowBox(string text)
    {
        if (!EnsureBox()) return;
        if (box.gameObject.activeSelf && boxShown == text) return;
        boxShown = text;
        boxText.text = text;
        box.DOKill();
        box.gameObject.SetActive(true);
        box.localScale = Vector3.one * 0.85f;
        box.DOScale(1f, 0.25f).SetEase(Ease.OutBack);
    }

    void HideBox(bool instant)
    {
        boxShown = null;
        if (box == null || !box.gameObject.activeSelf) return;
        box.DOKill();
        if (instant) { box.gameObject.SetActive(false); return; }
        box.DOScale(0.85f, 0.15f).SetEase(Ease.InSine).OnComplete(() => box.gameObject.SetActive(false));
    }

    bool EnsureBox()
    {
        if (box != null) return true;
        var ui = UIManager.Ins != null ? UIManager.Ins.GetUI<GamePlay>() : null;
        if (ui == null) return false;

        var go = new GameObject("TutorialBox", typeof(RectTransform));
        box = (RectTransform)go.transform;
        // Đặt cạnh tên level (cùng khung HUD, đã theo vùng an toàn), đè lên tên và vẽ trên cùng.
        var title = ui.titleText != null ? ui.titleText.rectTransform : null;
        if (title != null)
        {
            box.SetParent(title.parent, false);
            box.anchorMin = title.anchorMin; box.anchorMax = title.anchorMax;
            box.anchoredPosition = title.anchoredPosition + new Vector2(0f, boxOffsetY);
        }
        else
        {
            box.SetParent(ui.transform, false);
            box.anchorMin = box.anchorMax = new Vector2(0.5f, 1f);
            box.anchoredPosition = new Vector2(0f, -215f);
        }
        box.pivot = new Vector2(0.5f, 0.5f);
        box.sizeDelta = boxSize;
        box.SetAsLastSibling();
        var img = go.AddComponent<Image>();
        img.raycastTarget = false;
        if (boxSprite != null)
        {
            // Ảnh panel không có viền 9 mảnh trong import: tạo sprite cắt 9 mảnh lúc chạy (không cần đọc pixel).
            var r = boxSprite.rect;
            float bd = Mathf.Min(r.width, r.height) * 0.12f;
            slicedBox = Sprite.Create(boxSprite.texture, r, new Vector2(0.5f, 0.5f), boxSprite.pixelsPerUnit, 0,
                SpriteMeshType.FullRect, new Vector4(bd, bd, bd, bd));
            img.sprite = slicedBox;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 2.5f;   // thu góc lại cho hợp hộp thấp
        }

        var tgo = new GameObject("text", typeof(RectTransform));
        var trt = (RectTransform)tgo.transform;
        trt.SetParent(box, false);
        trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(40f, 18f); trt.offsetMax = new Vector2(-40f, -18f);
        var t = tgo.AddComponent<TextMeshProUGUI>();
        t.raycastTarget = false;
        if (ui.titleText != null) { t.font = ui.titleText.font; t.fontSharedMaterial = ui.titleText.fontSharedMaterial; t.color = ui.titleText.color; }
        t.alignment = TextAlignmentOptions.Center;
        t.enableAutoSizing = true;
        t.fontSizeMin = 26; t.fontSizeMax = 42;
        boxText = t;
        go.SetActive(false);
        return true;
    }

    void OnDestroy()
    {
        DOTween.Kill(this);
        if (box != null) box.DOKill();
        if (slicedBox != null) Destroy(slicedBox);
    }

    #endregion
}
