using System;
using System.Collections.Generic;

/// <summary>
/// Luật Make It Fit (GDD 2.1–2.4) — C# thuần, dùng chung với simulator.
///   - Bảng: một hoặc nhiều lưới; khay ("inventory") cũng là một lưới, tự sắp xếp lại khi chật.
///   - Đặt block lên bảng: đè lên block khác thì block bị đè bị đẩy về khay (displacement).
///   - Ghép: kéo A thả lên B -> rule (A,B) (hoặc rule bidir) -> bỏ A,B, sinh output tại chỗ B (không vừa thì cạnh đó / về khay).
///     Input có mặt trong output = công cụ được GIỮ LẠI (đứng yên), trừ 1 lượt dùng nếu có giới hạn (Uses), hết lượt thì mất.
///   - Block khoá (thiết bị cố định): không kéo/đặt được, chỉ làm món đích; khay chỉ trống khi đã dùng hết nó.
///   - Thắng: khay trống (không bắt buộc lấp đầy bảng).
/// Mọi thao tác trả về danh sách sự kiện để view chạy animation.
/// </summary>
public class PuzzleRules
{
    public const string InventoryId = "inventory";

    public class Grid
    {
        public string Id;
        public int Width, Height;
        public bool[,] Active;
        public string Tag;   // khe có tag: chỉ nhận block cùng tag
        public bool IsInventory => Id == InventoryId;
        public bool IsActive(Cell c) => c.x >= 0 && c.y >= 0 && c.x < Width && c.y < Height && Active[c.x, c.y];
    }

    public class Block
    {
        public int Uid;
        public BlockDef Def;
        public string GridId;
        public Cell Pos;
        /// <summary>Lượt dùng còn lại khi là công cụ giữ lại; 0 = không giới hạn.</summary>
        public int Uses;
        /// <summary>Lượt ban đầu của chính món này (blocks[].usableTimes hoặc defs[].usableTimes); dùng để biết đã dùng mấy lần.</summary>
        public int MaxUses;
        public bool Locked;
        /// <summary>Lineage (GDD 2.3): công cụ có giới hạn lượt đã bị "nuốt" vào món này — defId và lượt còn lại. null = không có.</summary>
        public List<KeyValuePair<string, int>> Carried;
        /// <summary>Chuỗi ổn định của Carried, dùng cho khoá trạng thái của bot.</summary>
        public string CarriedKey => Carried == null || Carried.Count == 0 ? "" : "{" + string.Join(",", Carried.ConvertAll(kv => kv.Key + ":" + kv.Value)) + "}";
        public IEnumerable<Cell> Cells() { foreach (var c in Def.Cells) yield return Pos + c; }
    }

    public enum EventType { Moved, Removed, Spawned }

    public struct RuleEvent
    {
        public EventType Type;
        public int Uid;
        public string GridId;
        public Cell Pos;
        public override string ToString() => $"{Type} #{Uid} {GridId}{Pos}";
    }

    public enum CombineResult { None, Combined, WrongDirection }

    public readonly Dictionary<string, Grid> Grids = new Dictionary<string, Grid>();
    public readonly Dictionary<string, BlockDef> Defs = new Dictionary<string, BlockDef>();
    public readonly Dictionary<int, Block> Blocks = new Dictionary<int, Block>();
    readonly List<CombineRuleModel> rules = new List<CombineRuleModel>();
    int nextUid = 1;

    public Grid Inventory => Grids[InventoryId];
    public int InventoryCount { get { int n = 0; foreach (var b in Blocks.Values) if (b.GridId == InventoryId) n++; return n; } }
    public bool IsWin => InventoryCount == 0;

    #region Khởi tạo

    public void Reset(LevelModel level)
    {
        Grids.Clear(); Defs.Clear(); Blocks.Clear(); rules.Clear();
        nextUid = 1;

        foreach (var g in level.grids)
        {
            var grid = new Grid { Id = g.id, Width = g.width, Height = g.height, Active = new bool[g.width, g.height], Tag = string.IsNullOrEmpty(g.tag) ? null : g.tag };
            for (int x = 0; x < g.width; x++)
            for (int y = 0; y < g.height; y++) grid.Active[x, y] = true;
            if (g.inactive != null) foreach (var s in g.inactive) { var c = Cell.Parse(s); grid.Active[c.x, c.y] = false; }
            Grids[g.id] = grid;
        }
        if (!Grids.ContainsKey(InventoryId)) throw new Exception("Level thiếu lưới 'inventory'");

        foreach (var d in level.defs) Defs[d.id] = BlockDef.From(d);
        foreach (var b in level.blocks)
        {
            var nb = AddBlock(b.def, b.grid, new Cell(b.x, b.y));
            if (b.usableTimes > 0) nb.Uses = nb.MaxUses = b.usableTimes;
            nb.Locked = b.locked;
        }
        if (level.rules != null) rules.AddRange(level.rules);
    }

    Block AddBlock(string defId, string gridId, Cell pos)
    {
        if (!Defs.TryGetValue(defId, out var def)) throw new Exception("Không có định nghĩa block " + defId);
        var b = new Block { Uid = nextUid++, Def = def, GridId = gridId, Pos = pos, Uses = def.Uses, MaxUses = def.Uses };
        Blocks[b.Uid] = b;
        return b;
    }

    public PuzzleRules Clone()
    {
        var c = new PuzzleRules();
        foreach (var kv in Grids) c.Grids[kv.Key] = kv.Value;   // lưới không đổi -> dùng chung
        foreach (var kv in Defs) c.Defs[kv.Key] = kv.Value;
        foreach (var b in Blocks.Values) c.Blocks[b.Uid] = new Block { Uid = b.Uid, Def = b.Def, GridId = b.GridId, Pos = b.Pos, Uses = b.Uses, MaxUses = b.MaxUses, Locked = b.Locked, Carried = b.Carried == null ? null : new List<KeyValuePair<string, int>>(b.Carried) };
        c.rules.AddRange(rules);
        c.nextUid = nextUid;
        return c;
    }

    #endregion

    #region Truy vấn

    /// <summary>Block nằm ở ô (grid, cell), bỏ qua block ignoreUid. -1 nếu trống.</summary>
    public int BlockAt(string gridId, Cell cell, int ignoreUid = -1)
    {
        foreach (var b in Blocks.Values)
        {
            if (b.Uid == ignoreUid || b.GridId != gridId) continue;
            foreach (var c in b.Cells()) if (c.Equals(cell)) return b.Uid;
        }
        return -1;
    }

    /// <summary>Mọi ô của block đặt tại pos đều nằm trong ô bật của lưới.</summary>
    public bool FitsShape(BlockDef def, Grid grid, Cell pos)
    {
        if (!grid.IsInventory && def.Tag != grid.Tag) return false;   // khe có tag chỉ nhận món cùng tag, món có tag chỉ vào khe của nó
        if (def.Trash && !grid.IsInventory) return false;   // rác chỉ nằm trong khay, bỏ bằng thùng rác
        foreach (var c in def.Cells) if (!grid.IsActive(pos + c)) return false;
        return true;
    }

    /// <summary>Vừa hình và không đè block khác.</summary>
    public bool IsFree(BlockDef def, string gridId, Cell pos, int ignoreUid = -1)
    {
        var grid = Grids[gridId];
        if (!FitsShape(def, grid, pos)) return false;
        foreach (var c in def.Cells) if (BlockAt(gridId, pos + c, ignoreUid) >= 0) return false;
        return true;
    }

    /// <summary>Các block sẽ bị đẩy về khay nếu đặt block uid tại (grid,pos).</summary>
    public List<int> Overlaps(int uid, string gridId, Cell pos)
    {
        var list = new List<int>();
        var def = Blocks[uid].Def;
        foreach (var c in def.Cells)
        {
            int other = BlockAt(gridId, pos + c, uid);
            if (other >= 0 && !list.Contains(other)) list.Add(other);
        }
        return list;
    }

    /// <summary>Thả block xuống (grid,pos) có hợp lệ không (bảng: được đè -> đẩy chỗ; khay: phải trống).</summary>
    public bool CanPlace(int uid, string gridId, Cell pos)
    {
        var b = Blocks[uid];
        if (b.Locked) return false;
        if (!Grids.TryGetValue(gridId, out var grid) || !FitsShape(b.Def, grid, pos)) return false;
        if (grid.IsInventory) return IsFree(b.Def, gridId, pos, uid);
        // Bảng: block bị đè phải có chỗ trong khay (sau khi block đang kéo rời khay).
        var displaced = Overlaps(uid, gridId, pos);
        if (displaced.Count == 0) return true;
        // Món khoá (VD ao đá L161) đứng yên: không được đè để đẩy nó về khay.
        foreach (int d in displaced) if (Blocks[d].Locked) return false;
        var sim = Clone();
        sim.Blocks[uid].GridId = "__held";
        foreach (int d in displaced) sim.Blocks[d].GridId = "__held";
        foreach (int d in displaced) if (!sim.TryPutInInventory(d, null)) return false;
        return true;
    }

    /// <summary>Rule ghép khi kéo block dragUid thả lên targetUid.</summary>
    public CombineResult ProbeCombine(int dragUid, int targetUid, out CombineRuleModel rule)
    {
        rule = null;
        if (dragUid == targetUid || !Blocks.ContainsKey(dragUid) || !Blocks.ContainsKey(targetUid)) return CombineResult.None;
        if (Blocks[dragUid].Locked) return CombineResult.None;
        string a = Blocks[dragUid].Def.Id, b = Blocks[targetUid].Def.Id;
        bool wrong = false;
        List<CombineRuleModel> hits = null;
        foreach (var r in rules)
        {
            if (r.inputs.Length != 2) continue;
            bool hit = r.inputs[0] == a && r.inputs[1] == b;
            if (!hit && r.inputs[0] == b && r.inputs[1] == a)
            {
                if (r.isBidirectional) hit = true; else wrong = true;
            }
            if (hit) (hits ??= new List<CombineRuleModel>()).Add(r);
        }
        if (hits == null) return wrong ? CombineResult.WrongDirection : CombineResult.None;
        rule = hits[0];
        // Nhiều rule cùng cặp input + công cụ dùng N lần: lần dùng thứ k chọn rule thứ k (VD bảng màu L26 lần lượt ra bút đen, vàng, xanh).
        if (hits.Count > 1)
        {
            foreach (var blk in new[] { Blocks[targetUid], Blocks[dragUid] })
            {
                if (blk.MaxUses <= 0 || System.Array.IndexOf(rule.outputs, blk.Def.Id) < 0) continue;
                int used = blk.MaxUses - blk.Uses;
                rule = hits[System.Math.Max(0, System.Math.Min(used, hits.Count - 1))];
                break;
            }
        }
        return CombineResult.Combined;
    }

    #endregion

    #region Thao tác

    /// <summary>Đặt block uid vào (grid,pos). Bảng: block bị đè về khay. false nếu không hợp lệ (không đổi gì).</summary>
    public bool TryPlace(int uid, string gridId, Cell pos, List<RuleEvent> events)
    {
        if (!CanPlace(uid, gridId, pos)) return false;
        var displaced = Overlaps(uid, gridId, pos);
        var b = Blocks[uid];
        b.GridId = gridId;
        b.Pos = pos;
        events?.Add(new RuleEvent { Type = EventType.Moved, Uid = uid, GridId = gridId, Pos = pos });
        foreach (int d in displaced) Blocks[d].GridId = "__held";
        foreach (int d in displaced) TryPutInInventory(d, events);
        return true;
    }

    /// <summary>Bỏ món rác vào thùng rác (GDD 2.3). false nếu không phải rác.</summary>
    public bool TryDiscard(int uid, List<RuleEvent> events)
    {
        if (!Blocks.TryGetValue(uid, out var b) || !b.Def.Trash) return false;
        Blocks.Remove(uid);
        events?.Add(new RuleEvent { Type = EventType.Removed, Uid = uid, GridId = b.GridId, Pos = b.Pos });
        return true;
    }

    /// <summary>Trả block về khay (tap block trên bảng — GDD 2.2). Khay chật thì sắp xếp lại.</summary>
    public bool ReturnToInventory(int uid, List<RuleEvent> events)
    {
        if (!Blocks.TryGetValue(uid, out var b) || b.GridId == InventoryId) return false;
        string oldGrid = b.GridId; var oldPos = b.Pos;
        b.GridId = "__held";
        if (TryPutInInventory(uid, events)) return true;
        b.GridId = oldGrid; b.Pos = oldPos;
        return false;
    }

    /// <summary>Kéo dragUid thả lên targetUid. Output đặt tại chỗ target nếu vừa; còn lại về khay.</summary>
    public CombineResult TryCombine(int dragUid, int targetUid, List<RuleEvent> events)
    {
        var result = ProbeCombine(dragUid, targetUid, out var rule);
        if (result != CombineResult.Combined) return result;

        var drag = Blocks[dragUid];
        var target = Blocks[targetUid];
        string gridId = target.GridId; var pos = target.Pos;

        // Công cụ: input có trong output thì giữ lại (bỏ 1 bản khỏi danh sách sinh mới), trừ lượt dùng.
        var spawn = new List<string>(rule.outputs);
        bool keepTarget = spawn.Remove(target.Def.Id);
        bool keepDrag = spawn.Remove(drag.Def.Id);
        if (keepTarget && target.Uses > 0 && --target.Uses == 0) keepTarget = false;
        if (keepDrag && drag.Uses > 0 && --drag.Uses == 0) keepDrag = false;

        // Lineage "nuốt rồi trả": công cụ có giới hạn lượt bị tiêu vào output khác thì output mang theo lượt còn lại;
        // khi một rule sau trả lại đúng công cụ đó, nó quay về với lượt còn lại trừ 1 (hết lượt thì không trả).
        var carried = new List<KeyValuePair<string, int>>();
        foreach (var (blk, kept) in new[] { (target, keepTarget), (drag, keepDrag) })
        {
            if (kept) continue;   // công cụ giữ lại thì giữ luôn lineage của nó
            if (blk.Carried != null) carried.AddRange(blk.Carried);
            if (blk.Uses > 0 && rule.outputs.Length > 0 && System.Array.IndexOf(rule.outputs, blk.Def.Id) < 0)
                carried.Add(new KeyValuePair<string, int>(blk.Def.Id, blk.Uses));
        }
        var outs = new List<string>(); var outUses = new List<int>();   // outUses: lượt còn lại nếu là công cụ được trả, 0 = món mới
        foreach (var id in spawn)
        {
            int k = carried.FindIndex(kv => kv.Key == id);
            if (k < 0) { outs.Add(id); outUses.Add(0); continue; }
            int left = carried[k].Value - 1;
            carried.RemoveAt(k);
            if (left > 0) { outs.Add(id); outUses.Add(left); }   // hết lượt thì không trả lại
        }

        if (!keepDrag)
        {
            Blocks.Remove(dragUid);
            events?.Add(new RuleEvent { Type = EventType.Removed, Uid = dragUid });
        }
        if (!keepTarget)
        {
            Blocks.Remove(targetUid);
            events?.Add(new RuleEvent { Type = EventType.Removed, Uid = targetUid, GridId = gridId, Pos = pos });
        }

        // Thiết bị khoá đổi trạng thái (VD chảo L81): món ra có def.Locked thì khoá tiếp nếu món đích/món kéo vốn đang khoá.
        bool fromLocked = target.Locked || drag.Locked;
        bool carriedGiven = false;
        for (int si = 0; si < outs.Count; si++)
        {
            string outId = outs[si];
            var nb = AddBlock(outId, "__held", pos);
            if (outUses[si] > 0) { nb.Uses = outUses[si]; nb.MaxUses = System.Math.Max(nb.MaxUses, nb.Uses); }
            if (fromLocked && nb.Def.Locked) nb.Locked = true;
            // Lineage đi cả qua thiết bị khoá đổi trạng thái (L149: bếp điện 2 lượt nằm trong chảo/nồi khoá rồi được trả).
            if (!carriedGiven && carried.Count > 0) { nb.Carried = carried; carriedGiven = true; }
            if (IsFree(nb.Def, gridId, pos, nb.Uid))
            {
                nb.GridId = gridId;
                events?.Add(new RuleEvent { Type = EventType.Spawned, Uid = nb.Uid, GridId = gridId, Pos = pos });
            }
            else if (FindNear(nb.Def, gridId, pos, nb.Uid, out var near))
            {
                nb.GridId = gridId; nb.Pos = near;
                events?.Add(new RuleEvent { Type = EventType.Spawned, Uid = nb.Uid, GridId = gridId, Pos = near });
            }
            else if (!TryPutInInventory(nb.Uid, events, EventType.Spawned))
            {
                // Khay đầy hẳn (không xảy ra ở level hợp lệ): để tạm ở ô gốc khay.
                nb.GridId = InventoryId; nb.Pos = new Cell(0, 0);
                events?.Add(new RuleEvent { Type = EventType.Spawned, Uid = nb.Uid, GridId = InventoryId, Pos = nb.Pos });
            }
        }
        return CombineResult.Combined;
    }

    /// <summary>Đưa block (đang ngoài lưới) vào khay: chỗ trống đầu tiên; không có thì sắp xếp lại cả khay (TryRepack).</summary>
    bool TryPutInInventory(int uid, List<RuleEvent> events, EventType evt = EventType.Moved)
    {
        var b = Blocks[uid];
        if (FindFree(b.Def, InventoryId, uid, out var pos))
        {
            b.GridId = InventoryId; b.Pos = pos;
            events?.Add(new RuleEvent { Type = evt, Uid = uid, GridId = InventoryId, Pos = pos });
            return true;
        }
        return Repack(uid, events, evt);
    }

    /// <summary>Chỗ trống gần pos nhất (khoảng cách Manhattan) trong cùng lưới — món ra thêm "xuất hiện cạnh chỗ ghép".</summary>
    bool FindNear(BlockDef def, string gridId, Cell pos, int ignoreUid, out Cell best)
    {
        var g = Grids[gridId];
        best = default;
        int bestD = int.MaxValue;
        for (int y = 0; y + def.Height <= g.Height; y++)
        for (int x = 0; x + def.Width <= g.Width; x++)
        {
            var p = new Cell(x, y);
            int d = Math.Abs(x - pos.x) + Math.Abs(y - pos.y);
            if (d < bestD && IsFree(def, gridId, p, ignoreUid)) { best = p; bestD = d; }
        }
        return bestD != int.MaxValue;
    }

    bool FindFree(BlockDef def, string gridId, int ignoreUid, out Cell pos)
    {
        var g = Grids[gridId];
        // Quét từ trên xuống, trái sang phải (khay đọc như danh sách).
        for (int y = g.Height - def.Height; y >= 0; y--)
        for (int x = 0; x + def.Width <= g.Width; x++)
        {
            var p = new Cell(x, y);
            if (IsFree(def, gridId, p, ignoreUid)) { pos = p; return true; }
        }
        pos = default;
        return false;
    }

    /// <summary>
    /// Xếp lại toàn bộ khay + block mới (lớn trước). Thử first-fit trước (giống bản cũ), không vừa thì quay lui
    /// qua mọi vị trí (giới hạn số bước). Thất bại thì giữ nguyên.
    /// </summary>
    bool Repack(int newUid, List<RuleEvent> events, EventType newEvt)
    {
        var members = new List<Block>();
        foreach (var b in Blocks.Values) if (b.GridId == InventoryId && !b.Locked) members.Add(b);   // khoá: đứng yên
        members.Add(Blocks[newUid]);
        members.Sort((p, q) => q.Def.Size != p.Def.Size ? q.Def.Size.CompareTo(p.Def.Size) : p.Uid.CompareTo(q.Uid));

        var backup = new Dictionary<int, (string, Cell)>();
        foreach (var m in members) { backup[m.Uid] = (m.GridId, m.Pos); m.GridId = "__held"; }

        int budget = RepackBudget;
        if (!PackFrom(members, 0, ref budget))
        {
            foreach (var kv in backup) { Blocks[kv.Key].GridId = kv.Value.Item1; Blocks[kv.Key].Pos = kv.Value.Item2; }
            return false;
        }
        foreach (var m in members)
        {
            var old = backup[m.Uid];
            if (m.Uid == newUid) events?.Add(new RuleEvent { Type = newEvt, Uid = m.Uid, GridId = InventoryId, Pos = m.Pos });
            else if (!old.Item2.Equals(m.Pos)) events?.Add(new RuleEvent { Type = EventType.Moved, Uid = m.Uid, GridId = InventoryId, Pos = m.Pos });
        }
        return true;
    }

    const int RepackBudget = 20000;

    /// <summary>Đặt members[i..] vào khay: thử các chỗ trống theo thứ tự quét của FindFree, quay lui khi kẹt.</summary>
    bool PackFrom(List<Block> members, int i, ref int budget)
    {
        if (i == members.Count) return true;
        var m = members[i];
        var g = Grids[InventoryId];
        for (int y = g.Height - m.Def.Height; y >= 0; y--)
        for (int x = 0; x + m.Def.Width <= g.Width; x++)
        {
            if (--budget < 0) return false;
            var p = new Cell(x, y);
            if (!IsFree(m.Def, InventoryId, p, m.Uid)) continue;
            m.GridId = InventoryId; m.Pos = p;
            if (PackFrom(members, i + 1, ref budget)) return true;
            m.GridId = "__held";
            if (budget < 0) return false;
        }
        return false;
    }

    #endregion
}
