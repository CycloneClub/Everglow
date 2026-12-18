using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.TownNPCs;

namespace Everglow.Yggdrasil.YggdrasilTown.Quests;

public static class YggdrasilQuestSources
{
	public static readonly QuestSourceBase Guard = new GuardSource();
	public static readonly QuestSourceBase Warden = new WardenSource();
	public static readonly QuestSourceBase Restauranteur = new RestauranteurSource();
	public static readonly QuestSourceBase CanteenMaid = new CanteenMaidSource();
	public static readonly QuestSourceBase TeahouseLady = new TeahouseLadySource();
	public static readonly QuestSourceBase InnKeeper = new InnKeeperSource();

	private sealed class GuardSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.Guard_Of_YggdrasilTown_Portrait.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<Guard_Of_YggdrasilTown>());
	}

	private sealed class WardenSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.Howard_Warden_Portrait.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<Howard_Warden>());
	}

	private sealed class RestauranteurSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.Restauranteur_Portrait.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<Restauranteur>());
	}

	private sealed class CanteenMaidSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.CanteenMaid_Portrait.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<CanteenMaid>());
	}

	private sealed class TeahouseLadySource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.TeahouseLady_Portrait.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<TeahouseLady>());
	}

	private sealed class InnKeeperSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.Innkeeper_Portrait.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<InnKeeper>());
	}
}
