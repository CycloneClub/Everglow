using Everglow.Commons.Mechanics.Quest.WorldSide.Abstractions;
using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.Core.Dialogue;
using Everglow.Commons.Mechanics.Quest.WorldSide;
using Everglow.Commons.Mechanics.Quest.WorldSide.Objectives;
using Everglow.Yggdrasil.YggdrasilTown.NPCs;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.TownNPCs;

namespace Everglow.Yggdrasil.YggdrasilTown.Quests.Request;

public sealed class Guard_Quest2 : YggdrasilRequestQuestBase
{
	public override QuestType Type => QuestType.Request;

	protected override Texture2D PortraitTexture => ModAsset.Guard_Of_YggdrasilTown_Portrait.Value;

	public override void Initialize()
	{
		Objectives
			.Add(new WorldTalkObjective(GiverNpcType)
				.WithDialogue(d => d.WithText("Dialogue.Objective0")))
			.Add(new WorldKillNPCObjective(ModContent.NPCType<CrimsonSpell>(), 1))
			.Add(new WorldTalkObjective(GiverNpcType)
				.WithDialogue(d => d.WithText("Dialogue.Objective2")));

		RewardItems.Add(new Item(ItemID.GoldCoin, 2));
	}

	private int GiverNpcType => ModContent.NPCType<Guard_Of_YggdrasilTown>();

	public override QuestSourceBase Source => YggdrasilQuestSources.Guard;

	public override bool CanUnlock() =>
		WorldQuestManager.Instance.GetQuest<Guard_Quest1>()?.State == WorldQuestState.Completed;

	public override string Description => State == WorldQuestState.Completed
		? Text("Dialogue.Objective2") : base.Description;
}
