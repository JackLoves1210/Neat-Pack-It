// Bấm nút máy ảnh ở màn thắng (bot/kiểm tra). Chạy: unity_mcp.py code Tools/unity/shoot.cs
var ws = GameController.Ins != null ? GameController.Ins.winSequence : null; if (ws == null) return "no WinSequence"; ws.Shoot(); return "shot";
