var gc = GameController.Ins; var bv = gc.Board; var r = bv.Rules;
var F = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
System.Func<string,int> uidOf = id => { int any = -1; foreach (var b in r.Blocks.Values) if (b.Def.Id == id) { if (b.GridId == PuzzleRules.InventoryId) return b.Uid; if (any < 0) any = b.Uid; } return any; };
System.Func<int,UnityEngine.Vector3> centerOf = u => { var b = r.Blocks[u]; return (UnityEngine.Vector3)typeof(PuzzleBoardView).GetMethod("BlockCenter", F).Invoke(bv, new object[]{ b.GridId, b.Pos, b.Def }); };
int src = uidOf("SRC");
UnityEngine.Vector2 from = centerOf(src), to;
string tgt = "TGT";
if (tgt.StartsWith("Grid")) { var d = r.Blocks[src].Def; to = (UnityEngine.Vector3)typeof(PuzzleBoardView).GetMethod("BlockCenter", F).Invoke(bv, new object[]{ tgt, new Cell(XX, YY), d }); }
else to = centerOf(uidOf(tgt));
from += new UnityEngine.Vector2(0.03f, 0.02f);
gc.OnPointerDown(from);
for (int i = 1; i <= 12; i++) gc.OnDrag(UnityEngine.Vector2.Lerp(from, to, i / 12f));
gc.OnPointerUp(to);
return "SRC -> TGT";
