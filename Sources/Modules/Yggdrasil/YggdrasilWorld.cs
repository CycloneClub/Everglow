using Everglow.Commons.Mechanics.Quest.PlayerSide;
using Everglow.Yggdrasil.YggdrasilTown;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Quests.MainStory;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using SubworldLibrary;
using Terraria.WorldBuilding;

namespace Everglow.Yggdrasil;

public class YggdrasilWorld : Subworld
{
	internal const int WidthInTiles = 2000;
	internal const int HeightInTiles = 21000;

	public readonly struct TwilightBubble
	{
		public Vector2 Center { get; }

		public float Radius { get; }

		public TwilightBubble(Vector2 center, float radius)
		{
			Center = center;
			Radius = radius;
		}
	}

	public static Point KelpCurtain_IsleOfBloom_CaveCenter;
	public static readonly List<TwilightBubble> TwilightBubbles = new List<TwilightBubble>();

	public static bool InYggdrasil => SubworldSystem.IsActive<YggdrasilWorld>();

	public static float YggdrasilTimer = 0;
	public Vector2 StoneCageOfChallengesCenter = Vector2.zeroVector;

	/// <summary>
	/// After feeding the Giant Ghost Claw Barnacle by the flesh of Vampire Carpet, players can enter the underwater treasury.
	/// </summary>
	public static bool CanEnterTheGiantGhoseClawBarnacle = false;

	public override int Width => WidthInTiles;

	public override int Height => HeightInTiles;

	public override bool NormalUpdates => true;

#if DEBUG
	public override bool ShouldSave => false;
#else
	public override bool ShouldSave => true;
#endif

	public override List<GenPass> Tasks => new List<GenPass>()
	{
		new WorldGeneration.YggdrasilWorldGeneration.YggdrasilWorldGenPass(),
	};

	public override void OnEnter()
	{
		SubworldSystem.hideUnderworld = true;
		if (!PlayerQuestManager.Instance.Quests.Contains(new TownAccessCard_Quest()))
		{
			PlayerQuestManager.Instance.AddQuest(new TownAccessCard_Quest(), PlayerQuestState.Available);
		}
	}

	public override void OnLoad()
	{
		Main.worldSurface = Main.maxTilesY - 100;
		Main.rockLayer = Main.maxTilesY - 50;
		StoneCageOfChallengesCenter = Vector2.Zero;
		YggdrasilTownBiome.GetBiomeCenter();
		YggdrasilTownCentralSystem.RestoreTownResidents();
	}

	public override void Load()
	{
		if (!Main.dedServ)
		{
			On_WorldGen.clearWorld += ClearWorld;
		}
		IL_Liquid.Update += SkipUnderworldEvaporation;
		IL_Projectile.CanExplodeTile += AllowUnderworldExplosions;
		IL_Item.DespawnIfMeetingConditions += SkipFallenStarDespawn;
	}

	public override void Unload()
	{
		if (!Main.dedServ)
		{
			On_WorldGen.clearWorld -= ClearWorld;
		}
		IL_Liquid.Update -= SkipUnderworldEvaporation;
		IL_Projectile.CanExplodeTile -= AllowUnderworldExplosions;
		IL_Item.DespawnIfMeetingConditions -= SkipFallenStarDespawn;
	}

	/// <summary>
	/// In Yggdrasil, take the same branch as <c>y &lt;= UnderworldLayer</c> so underworld water is not reduced.
	/// </summary>
	private static void SkipUnderworldEvaporation(ILContext il)
	{
		ILCursor cursor = new(il);
		if (!cursor.TryGotoNext(
			i => i.MatchLdarg(0),
			i => i.MatchLdfld(typeof(Liquid), "y"),
			i => i.MatchCall<Main>("get_UnderworldLayer")))
		{
			throw new InvalidOperationException("Water evaporation check was not found in Liquid.Update.");
		}

		Instruction branch = cursor.Instrs[cursor.Index + 3];
		if (!branch.MatchBle(out ILLabel skipEvaporation))
		{
			throw new InvalidOperationException("Water evaporation branch was not found in Liquid.Update.");
		}

		cursor.EmitDelegate<Func<bool>>(() => InYggdrasil);
		cursor.Emit(OpCodes.Brtrue, skipEvaporation);
	}

	/// <summary>
	/// Fallen stars despawn at dawn. In Yggdrasil, skip that check.
	/// </summary>
	private static void SkipFallenStarDespawn(ILContext il)
	{
		ILCursor cursor = new(il);
		if (!cursor.TryGotoNext(
			i => i.MatchLdarg(0),
			i => i.MatchLdfld<Item>(nameof(Item.type)),
			i => i.MatchLdcI4(ItemID.FallenStar),
			i => i.MatchBneUn(out _)))
		{
			throw new InvalidOperationException("Fallen star dawn despawn was not found in Item.DespawnIfMeetingConditions.");
		}

		Instruction branch = cursor.Instrs[cursor.Index + 3];
		if (!branch.MatchBneUn(out ILLabel skipDespawn))
		{
			throw new InvalidOperationException("Fallen star dawn despawn branch was not found in Item.DespawnIfMeetingConditions.");
		}

		cursor.EmitDelegate<Func<bool>>(() => InYggdrasil);
		cursor.Emit(OpCodes.Brtrue, skipDespawn);
	}

	/// <summary>
	/// Before hardmode, a Hellforge at or below the underworld cannot be exploded. In Yggdrasil, take the same branch as <c>y &lt; UnderworldLayer</c>.
	/// </summary>
	private static void AllowUnderworldExplosions(ILContext il)
	{
		ILCursor cursor = new(il);
		if (!cursor.TryGotoNext(
			i => i.MatchLdarg(2),
			i => i.MatchCall<Main>("get_UnderworldLayer"),
			i => i.MatchBlt(out _)))
		{
			throw new InvalidOperationException("Underworld explosion check was not found in Projectile.CanExplodeTile.");
		}

		Instruction branch = cursor.Instrs[cursor.Index + 2];
		if (!branch.MatchBlt(out ILLabel allowExplosion))
		{
			throw new InvalidOperationException("Underworld explosion branch was not found in Projectile.CanExplodeTile.");
		}

		cursor.EmitDelegate<Func<bool>>(() => InYggdrasil);
		cursor.Emit(OpCodes.Brtrue, allowExplosion);
	}

	private static void ClearWorld(On_WorldGen.orig_clearWorld orig)
	{
		// SubworldLibrary 在 clearWorld 入口扩容，但不会释放被替换的地图目标。
		var previous = InYggdrasil ? Main.instance.mapTarget : null;
		try
		{
			orig();
		}
		finally
		{
			if (previous != null && !ReferenceEquals(previous, Main.instance.mapTarget))
			{
				// 回到主线程后再排除复用项，并按引用去重。
				Main.QueueMainThreadAction(() =>
				{
					var current = Main.instance.mapTarget?.Cast<RenderTarget2D>() ?? [];
					foreach (var target in previous.Cast<RenderTarget2D>().Except<RenderTarget2D>(current, ReferenceEqualityComparer.Instance))
					{
						if (target is { IsDisposed: false })
						{
							target.Dispose();
						}
					}
				});
			}
		}
	}
}
