namespace Everglow.Commons.VFX.Scene;

/// <summary>管理当前世界中场景图格的扫描记录，以及由这些图格复用的持久特效。</summary>
public class SceneVFXSystem : ModSystem
{
	private sealed class SceneRecord(int tileType)
	{
		public int TileType { get; } = tileType;

		public bool ScanHandled;
		public Dictionary<Type, TileVFX> Effects;
	}

	private static readonly Dictionary<Point, SceneRecord> scenes = [];
	private static Vector2? lastCheckScreenPosition;

	/// <summary>取得坐标对应的记录。宿主类型改变时，先停用旧宿主的特效。</summary>
	private static SceneRecord GetOrCreateRecord(Point origin, int tileType)
	{
		if (scenes.TryGetValue(origin, out var record))
		{
			if (record.TileType == tileType)
			{
				return record;
			}
			RemoveScene(origin.X, origin.Y);
		}
		return scenes[origin] = new SceneRecord(tileType);
	}

	/// <summary>首次扫描时调用宿主的 AddScene。即使当前图格帧无需创建特效，也会记为已处理。</summary>
	public static void EnsureScene(int i, int j, ISceneTile host = null)
	{
		if (Main.dedServ)
		{
			return;
		}
		var origin = new Point(i, j);
		var tile = Main.tile[i, j];
		if (scenes.TryGetValue(origin, out var record))
		{
			if (!tile.HasTile || record.TileType != tile.TileType)
			{
				RemoveScene(i, j);
			}
			else if (record.ScanHandled)
			{
				return;
			}
		}
		if (!tile.HasTile || (host ??= TileLoader.GetTile(tile.TileType) as ISceneTile) == null)
		{
			return;
		}

		record = GetOrCreateRecord(origin, tile.TileType);
		record.ScanHandled = true;
		try
		{
			host.AddScene(i, j);
		}
		catch
		{
			InvalidateScan(origin, record.TileType);
			throw;
		}
	}

	/// <summary>复用同一宿主上仍活跃的同类型特效，仅在创建实例时调用 initialize。</summary>
	public static void EnsurePersistentScene<T>(int i, int j, int tileType, Action<T> initialize = null)
		where T : TileVFX, new()
	{
		if (Main.dedServ)
		{
			return;
		}
		var origin = new Point(i, j);
		var record = GetOrCreateRecord(origin, tileType);
		var effects = record.Effects ??= [];
		if (effects.TryGetValue(typeof(T), out var previous) && previous.Active)
		{
			return;
		}
		var scene = new T
		{
			OriginTilePos = origin,
			OriginTileType = tileType,
			Position = origin.ToWorldCoordinates(),
			MaxDiatanceOutOfScreen = float.PositiveInfinity,
		};
		effects[typeof(T)] = scene;
		try
		{
			initialize?.Invoke(scene);
			Ins.VFXManager.Add(scene);
		}
		catch
		{
			scene.Kill();
			throw;
		}
	}

	/// <summary>释放当前实例并允许宿主再次扫描。同格的其他类型特效可继续复用。</summary>
	internal static void ReleaseScene(TileVFX scene)
	{
		var origin = scene.OriginTilePos;
		if (!scenes.TryGetValue(origin, out var record) || record.TileType != scene.OriginTileType)
		{
			return;
		}
		if (record.Effects != null && record.Effects.TryGetValue(scene.GetType(), out var current))
		{
			if (!ReferenceEquals(current, scene))
			{
				return;
			}
			record.Effects.Remove(scene.GetType());
		}
		InvalidateScan(origin, scene.OriginTileType);
	}

	/// <summary>让匹配的宿主在下次扫描时重新处理；没有登记特效的记录可直接移除。</summary>
	internal static void InvalidateScan(Point origin, int tileType)
	{
		if (scenes.TryGetValue(origin, out var record) && record.TileType == tileType)
		{
			record.ScanHandled = false;
			if (record.Effects == null || record.Effects.Count == 0)
			{
				scenes.Remove(origin);
			}
		}
	}

	/// <summary>移除该坐标的扫描记录并停用宿主的全部持久特效。</summary>
	public static void RemoveScene(int i, int j)
	{
		if (scenes.Remove(new Point(i, j), out var record))
		{
			DeactivateEffects(record);
		}
	}

	/// <summary>停用记录中的全部实例，供特效管理器清理。</summary>
	private static void DeactivateEffects(SceneRecord record)
	{
		if (record.Effects != null)
		{
			foreach (var effect in record.Effects.Values)
			{
				effect.Active = false;
			}
		}
	}

	/// <summary>清空所有宿主记录并重置扫描位置，使当前视野中的场景可以重新建立。</summary>
	internal static void ClearScenes()
	{
		foreach (var record in scenes.Values)
		{
			DeactivateEffects(record);
		}
		scenes.Clear();
		lastCheckScreenPosition = null;
	}

	private float maxUpdateDistance = 800;
	private float rescanTriggerDistance = 150;

	/// <summary>首次更新或镜头移动超过阈值时，扫描视野及其外围的场景图格。</summary>
	public override void PreUpdateDusts()
	{
		if (Main.dedServ)
		{
			return;
		}
		if (lastCheckScreenPosition is not Vector2 last || Vector2.DistanceSquared(last, Main.screenPosition) > rescanTriggerDistance * rescanTriggerDistance)
		{
			lastCheckScreenPosition = Main.screenPosition;
			int startX = (int)((Main.screenPosition.X - maxUpdateDistance) / 16f);
			startX = Math.Max(startX, 20);
			int endX = (int)((Main.screenPosition.X + Main.screenWidth + maxUpdateDistance) / 16f);
			endX = Math.Min(endX, Main.maxTilesX - 20);
			int startY = (int)((Main.screenPosition.Y - maxUpdateDistance) / 16f);
			startY = Math.Max(startY, 20);
			int endY = (int)((Main.screenPosition.Y + Main.screenHeight + maxUpdateDistance) / 16f);
			endY = Math.Min(endY, Main.maxTilesY - 20);
			for (int x = startX; x < endX; x++)
			{
				for (int y = startY; y < endY; y++)
				{
					EnsureScene(x, y);
				}
			}
		}
	}

	/// <summary>进入世界时重置场景缓存，避免不同世界中相同坐标的宿主共用记录。</summary>
	public override void OnWorldLoad() => ClearScenes();

	/// <summary>离开世界时释放场景记录和特效引用。</summary>
	public override void OnWorldUnload() => ClearScenes();

	public class SceneTileBehavior : GlobalTile
	{
		/// <summary>放置图格时立即检查场景，使镜头静止时也能创建新特效。</summary>
		public override void PlaceInWorld(int i, int j, int type, Item item) => EnsureScene(i, j);

		/// <summary>成功破坏图格时清理场景，使原址重新放置的宿主可以独立初始化。</summary>
		public override void KillTile(int i, int j, int type, ref bool fail, ref bool effectOnly, ref bool noItem)
		{
			if (!fail && !effectOnly)
			{
				RemoveScene(i, j);
			}
		}
	}
}
