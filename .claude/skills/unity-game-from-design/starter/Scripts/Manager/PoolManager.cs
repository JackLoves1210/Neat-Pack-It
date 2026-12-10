/// <summary>
/// Pool của game: logic ở core (PoolManagerBase). List pools (PoolType -> prefab) do builder điền.
/// Spawn có parent: PoolManager.Ins.SpawnUnder&lt;T&gt;(type, parent, localPos, rot, scale); trả: Despawn(type, go).
/// Không bao giờ Destroy object của pool.
/// </summary>
public class PoolManager : PoolManagerBase<PoolManager, PoolType>
{
}
