"""
Gọi Unity MCP (MCP for Unity, server HTTP ở http://127.0.0.1:8080/mcp) từ dòng lệnh — dùng khi phiên Claude
KHÔNG có tool Unity MCP nhưng Unity đang mở project và server đang chạy (Console Unity: "Server ready on ...").

  python unity_mcp.py instances                      # liệt kê editor đang kết nối
  python unity_mcp.py select <hash|tên project>      # chọn editor (bắt buộc nếu mở nhiều project)
  python unity_mcp.py tools                          # liệt kê tool
  python unity_mcp.py call <tool> '<json args>'      # gọi tool, VD: call execute_menu_item '{"menu_path":"MyGame/Build Game"}'
  python unity_mcp.py code <file.cs>                 # chạy C# trong Editor (thân hàm, có thể return chuỗi)
  python unity_mcp.py snapshot <w> <h> <out.png>     # chụp Game (world + UI Overlay) ra PNG, chạy được khi Unity ở nền
  python unity_mcp.py snapshot <w> <h> <out.png> --live   # như trên nhưng KHÔNG hoàn tất tween (chụp giữa animation)

Mẹo khi Unity không được focus (AI điều khiển từ ngoài):
  - Play Mode gần như đứng frame -> sau khi vào Play chạy: code với "UnityEngine.Application.runInBackground = true; return \"ok\";"
  - Tween (fade popup) chưa chạy -> snapshot đã tự gọi DOTween.CompleteAll trước khi chụp.
  - Screenshot của manage_camera không chụp được UI Overlay khi ở nền -> dùng snapshot.
  - snapshot không đổi độ phân giải Game view: kiểm tỉ lệ màn hình thật thì đổi Game view trong Unity.
"""
import json
import os
import sys
import tempfile
import urllib.error
import urllib.request

URL = os.environ.get("UNITY_MCP_URL", "http://127.0.0.1:8080/mcp")
STATE = os.path.join(tempfile.gettempdir(), "unity_mcp_session.json")


def _post(payload, sid=None):
    headers = {"Content-Type": "application/json", "Accept": "application/json, text/event-stream"}
    if sid:
        headers["mcp-session-id"] = sid
    req = urllib.request.Request(URL, data=json.dumps(payload).encode(), headers=headers)
    with urllib.request.urlopen(req, timeout=600) as r:
        new_sid = r.headers.get("mcp-session-id")
        body = r.read().decode("utf-8", "replace")
    msgs = [json.loads(line[5:]) for line in body.splitlines() if line.startswith("data:")]
    if not msgs and body.strip():
        msgs.append(json.loads(body))
    return new_sid, msgs


def _load_state():
    try:
        with open(STATE, encoding="utf-8") as f:
            return json.load(f)
    except (OSError, ValueError):
        return {}


def _save_state(state):
    with open(STATE, "w", encoding="utf-8") as f:
        json.dump(state, f)


def _session(fresh=False):
    state = _load_state()
    if state.get("sid") and not fresh:
        return state["sid"]
    sid, _ = _post({"jsonrpc": "2.0", "id": 1, "method": "initialize", "params": {
        "protocolVersion": "2025-03-26", "capabilities": {}, "clientInfo": {"name": "unity_mcp.py", "version": "1"}}})
    _post({"jsonrpc": "2.0", "method": "notifications/initialized"}, sid)
    state["sid"] = sid
    _save_state(state)
    if state.get("instance"):   # session mới -> chọn lại editor
        _rpc("tools/call", {"name": "set_active_instance", "arguments": {"instance": state["instance"]}}, sid)
    return sid


def _rpc(method, params, sid=None):
    _, msgs = _post({"jsonrpc": "2.0", "id": 2, "method": method, "params": params}, sid)
    for m in msgs:
        if "result" in m or "error" in m:
            return m
    return {}


def rpc(method, params):
    try:
        return _rpc(method, params, _session())
    except urllib.error.HTTPError as e:
        if e.code in (400, 404):
            return _rpc(method, params, _session(fresh=True))
        raise


def call_tool(name, args):
    res = rpc("tools/call", {"name": name, "arguments": args}).get("result", {})
    texts = [c.get("text", "") for c in res.get("content", []) if c.get("type") == "text"]
    return "\n".join(texts) if texts else json.dumps(res)


def run_code(code):
    out = call_tool("execute_code", {"action": "execute", "code": code})
    try:
        data = json.loads(out)
        if data.get("success"):
            return str(data.get("data", {}).get("result"))
    except ValueError:
        pass
    return out


SNAPSHOT_CS = r'''
__COMPLETE__
var cam = UnityEngine.Camera.main;
if (cam == null) return "no Main Camera";
int w = __W__, h = __H__;
var canvases = new System.Collections.Generic.List<UnityEngine.Canvas>();
foreach (var c in UnityEngine.Object.FindObjectsByType<UnityEngine.Canvas>(UnityEngine.FindObjectsSortMode.None))
  if (c.isRootCanvas && c.renderMode == UnityEngine.RenderMode.ScreenSpaceOverlay && c.gameObject.activeInHierarchy) canvases.Add(c);
var rt = new UnityEngine.RenderTexture(w, h, 24);
var oldTarget = cam.targetTexture;
cam.targetTexture = rt;
var orders = new int[canvases.Count];
for (int i = 0; i < canvases.Count; i++)
{
  var c = canvases[i];
  orders[i] = c.sortingOrder;
  c.renderMode = UnityEngine.RenderMode.ScreenSpaceCamera; c.worldCamera = cam; c.planeDistance = 5;
  c.sortingOrder = orders[i] + 30000;   // UI luôn trên sprite world (như Overlay thật)
}
UnityEngine.Canvas.ForceUpdateCanvases();
cam.Render();
UnityEngine.RenderTexture.active = rt;
var tex = new UnityEngine.Texture2D(w, h, UnityEngine.TextureFormat.RGB24, false);
tex.ReadPixels(new UnityEngine.Rect(0, 0, w, h), 0, 0);
tex.Apply();
UnityEngine.RenderTexture.active = null;
cam.targetTexture = oldTarget;
for (int i = 0; i < canvases.Count; i++) { canvases[i].renderMode = UnityEngine.RenderMode.ScreenSpaceOverlay; canvases[i].sortingOrder = orders[i]; }
UnityEngine.Object.DestroyImmediate(rt);
System.IO.File.WriteAllBytes("__OUT__", tex.EncodeToPNG());
return "saved __OUT__ (" + canvases.Count + " canvas)";
'''


def main():
    sys.stdout.reconfigure(encoding="utf-8")
    if len(sys.argv) < 2:
        print(__doc__)
        return
    cmd = sys.argv[1]
    if cmd == "instances":
        res = rpc("resources/read", {"uri": "mcpforunity://instances"}).get("result", {})
        for c in res.get("contents", []):
            print(c.get("text"))
    elif cmd == "select":
        want = sys.argv[2]
        res = rpc("resources/read", {"uri": "mcpforunity://instances"}).get("result", {})
        instances = json.loads(res["contents"][0]["text"]).get("instances", [])
        match = next((i for i in instances if want in (i["hash"], i["name"], i["id"]) or i["hash"].startswith(want)), None)
        if not match:
            print("Không thấy editor:", want, "— có:", [i["id"] for i in instances])
            sys.exit(1)
        state = _load_state()
        state["instance"] = match["hash"]
        _save_state(state)
        print(call_tool("set_active_instance", {"instance": match["hash"]}))
    elif cmd == "tools":
        for t in rpc("tools/list", {}).get("result", {}).get("tools", []):
            print(t["name"], "-", (t.get("description") or "").split("\n")[0][:100])
    elif cmd == "call":
        args = json.loads(sys.argv[3]) if len(sys.argv) > 3 else {}
        print(call_tool(sys.argv[2], args))
    elif cmd == "code":
        with open(sys.argv[2], encoding="utf-8") as f:
            print(run_code(f.read()))
    elif cmd == "snapshot":
        w, h, out = sys.argv[2], sys.argv[3], os.path.abspath(sys.argv[4]).replace("\\", "/")
        live = "--live" in sys.argv[5:]
        code = SNAPSHOT_CS.replace("__COMPLETE__", "" if live else "DG.Tweening.DOTween.CompleteAll(true);")
        print(run_code(code.replace("__W__", w).replace("__H__", h).replace("__OUT__", out)))
    else:
        print(__doc__)


if __name__ == "__main__":
    main()
