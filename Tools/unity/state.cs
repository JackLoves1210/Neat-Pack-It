var gc = GameController.Ins; var lm = LevelManager.Ins;
string open = ""; foreach (var c in UnityEngine.Object.FindObjectsByType<UICanvas>(UnityEngine.FindObjectsSortMode.None)) if (c.gameObject.activeInHierarchy) open += c.GetType().Name + ",";
var s = "scene=" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name + " open=" + open;
if (gc == null || gc.Board == null) return s + " board=null";
s += " idx=" + lm.PlayingIndex + " playing=" + lm.IsPlaying + " progress=" + lm.ProgressIndex + " hasBoard=" + gc.HasBoard + " scenes=" + UnityEngine.SceneManagement.SceneManager.sceneCount + " last=" + UnityEngine.SceneManagement.SceneManager.GetSceneAt(UnityEngine.SceneManagement.SceneManager.sceneCount-1).name + " time=" + gc.Clock.Remaining.ToString("0.0") + " win=" + gc.Board.Rules.IsWin + " pool=" + PoolManager.Ins.transform.childCount + " |";
foreach (var b in gc.Board.Rules.Blocks.Values) s += " " + b.Def.Id + "@" + b.GridId + b.Pos;
return s;
