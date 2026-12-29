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
	public static readonly QuestSourceBase Herm = new HermSource();
	public static readonly QuestSourceBase GuildReceptionist = new GuildReceptionistSource();
	public static readonly QuestSourceBase AdventurersGuild = new AdventurersGuildSource();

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

	private sealed class HermSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.Herm_Portrait.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<Herm>());
	}

	private sealed class GuildReceptionistSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.QuestCounter_Consultant.Value;

		public override string Name => Lang.GetNPCNameValue(ModContent.NPCType<QuestCounter_Consultant>());
	}

	private sealed class AdventurersGuildSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.YggdrasilUnionIcon.Value;

		public override Texture2D SubSourceFrame => ModAsset.YggdrasilUnionFrame.Value;

		public override string Name => QuestText.Get("Sources.AdventurersGuild");
	}
}
