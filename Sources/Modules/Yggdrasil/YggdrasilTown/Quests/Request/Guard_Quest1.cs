using Everglow.Commons.Mechanics.Quest.WorldSide.Abstractions;
using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.Core.Dialogue;
using Everglow.Commons.Mechanics.Quest.WorldSide;
using Everglow.Commons.Mechanics.Quest.WorldSide.Objectives;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.TownNPCs;

namespace Everglow.Yggdrasil.YggdrasilTown.Quests.Request;

public sealed class Guard_Quest1 : YggdrasilRequestQuestBase
{
	public override QuestType Type => QuestType.Request;

	protected override Texture2D PortraitTexture => ModAsset.Guard_Of_YggdrasilTown_Portrait.Value;

	public override void Initialize()
	{
		Objectives
			.Add(new WorldGiveObjective(GiverNpcType, ItemID.Ale, 5)
				.WithDialogue(d => d
					.WithText("Dialogue.Request")
					.WithCompletionText("Dialogue.Success")));

		RewardItems.Add(new Item(ItemID.GoldCoin, 4));
		RewardItems.Add(new Item(ItemID.Gel, 25));
	}

	private int GiverNpcType => ModContent.NPCType<Guard_Of_YggdrasilTown>();

	public override QuestSourceBase Source => YggdrasilQuestSources.Guard;

	public override bool CanUnlock() => true;
}
