// Trạng thái sau khi bot chơi: popupWin (đã hiện PopupWin), playing, busy. Chạy: unity_mcp.py code Tools/unity/winstate.cs
var p = UIManager.Ins.GetUI<PopupWin>(); return "popupWin=" + (p != null && p.gameObject.activeInHierarchy) + " playing=" + LevelManager.Ins.IsPlaying + " busy=" + GameController.Ins.IsBusy;
