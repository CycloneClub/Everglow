using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.Core.Dialogue;
using Everglow.Commons.Mechanics.Quest.WorldSide;
using Everglow.Commons.Mechanics.Quest.WorldSide.Abstractions;
using Everglow.Commons.Mechanics.Quest.WorldSide.Objectives;
using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Ores;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.TownNPCs;
using MathNet.Numerics.Differentiation;

namespace Everglow.Yggdrasil.YggdrasilTown.Quests.Request;

public sealed class InnKeeper_Quest1 : YggdrasilRequestQuestBase
{
	public override QuestType Type => QuestType.Request;

	protected override Texture2D PortraitTexture => ModAsset.Innkeeper_Portrait.Value;

	public override void Initialize()
	{
		WorldGiveObjective quest = new WorldGiveObjective(GiverNpcType, ModContent.ItemType<CyanVineOre>(), 5)
			.WithDialogue(d => d
				.WithText("Dialogue.Intro")
				.WithCompletionText("Dialogue.Complete"));
		Objectives.Add(quest);

		RewardItems.Add(new Item(ItemID.GoldCoin, 1));
	}

	private int GiverNpcType => ModContent.NPCType<InnKeeper>();

	public override QuestSourceBase Source => YggdrasilQuestSources.InnKeeper;

	public override bool CanUnlock()
	{
		foreach (var player in Main.ActivePlayers)
		{
			if (player.HasItemInInventoryOrOpenVoidBag(ModContent.ItemType<CyanVineOre>())
				|| player.HasItemInInventoryOrOpenVoidBag(ModContent.ItemType<CyanVineBar>()))
			{
				return true;
			}
		}

		return false;
	}
}
