var gc = GameController.Ins; var bv = gc.Board; var r = bv.Rules;
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
System.Func<string,int> uidOf = id => { int any = -1; foreach (var b in r.Blocks.Values) if (b.Def.Id == id) { if (b.GridId == PuzzleRules.InventoryId) return b.Uid; if (any < 0) any = b.Uid; } return any; };
System.Func<int,UnityEngine.Vector3> centerOf = u => { var b = r.Blocks[u]; return (UnityEngine.Vector3)typeof(PuzzleBoardView).GetMethod("BlockCenter", F).Invoke(bv, new object[]{ b.GridId, b.Pos, b.Def }); };
int src = uidOf("SRC");
UnityEngine.Vector2 from = centerOf(src), to;
string tgt = "TGT";
if (tgt.StartsWith("Grid")) { var d = r.Blocks[src].Def; to = (UnityEngine.Vector3)typeof(PuzzleBoardView).GetMethod("BlockCenter", F).Invoke(bv, new object[]{ tgt, new Cell(XX, YY), d }); }
else if (tgt != "TRASH") {
  // Ghép 2 món cùng loại (vd khăn lên khăn): đích phải là món khác nguồn.
  int tu = uidOf(tgt);
  if (tu == src) { tu = -1; foreach (var b in r.Blocks.Values) if (b.Def.Id == tgt && b.Uid != src) { tu = b.Uid; if (b.GridId == PuzzleRules.InventoryId) break; } }
  to = centerOf(tu); }
else to = from;
// Món không chữ nhật: tâm khung có thể là ô trống -> bấm vào tâm ô đầu tiên của hình (giữ nguyên độ lệch khi thả).
{ var sb = r.Blocks[src]; var d0 = sb.Def; var c0 = d0.Cells[0];
  UnityEngine.Vector2 p00 = (UnityEngine.Vector3)typeof(PuzzleBoardView).GetMethod("BlockCenter", F).Invoke(bv, new object[]{ sb.GridId, new Cell(0, 0), d0 });
  UnityEngine.Vector2 p10 = (UnityEngine.Vector3)typeof(PuzzleBoardView).GetMethod("BlockCenter", F).Invoke(bv, new object[]{ sb.GridId, new Cell(1, 0), d0 });
  float pitch = (p10 - p00).magnitude;
  if (d0.Cells.Length < d0.Width * d0.Height) { var off = new UnityEngine.Vector2((c0.x + 0.5f - d0.Width * 0.5f) * pitch, (c0.y + 0.5f - d0.Height * 0.5f) * pitch); from += off; to += off; } }
from += new UnityEngine.Vector2(0.03f, 0.02f);
gc.OnPointerDown(from);
// Rác: thùng rác chỉ hiện khi đang cầm rác -> lấy vị trí sau khi nhấc
if (tgt == "TRASH") { gc.OnDrag(from + new UnityEngine.Vector2(0.4f, 0.4f)); to = ((UnityEngine.SpriteRenderer)typeof(PuzzleBoardView).GetField("trashBin", F).GetValue(bv)).transform.position; }
for (int i = 1; i <= 12; i++) gc.OnDrag(UnityEngine.Vector2.Lerp(from, to, i / 12f));
gc.OnPointerUp(to);
return "SRC -> TGT";
