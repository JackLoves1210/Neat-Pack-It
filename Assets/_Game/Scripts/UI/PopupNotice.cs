using TMPro;
using UnityEngine.UI;

/// <summary>Popup thông báo chung (ui_notice + nút OK): hết nội dung, tính năng sắp có...</summary>
public class PopupNotice : UICanvas
{
    public TMP_Text titleText;
    public TMP_Text messageText;
    public Button btnOk;

    public override void Awake()
    {
        base.Awake();
        btnOk.onClick.AddListener(CloseDirectly);
    }

    public static void Show(string title, string message)
    {
        var ui = UIManager.Ins.OpenUI<PopupNotice>();
        ui.titleText.text = title;
        ui.messageText.text = message;
    }
}
