using Everglow.Commons.Mechanics.Quest.PlayerSide.Abstractions;
using Everglow.Commons.Mechanics.Quest.PlayerSide.Objectives;
using Everglow.Commons.Mechanics.Quest.Presentation.Adapters;
using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Everglow.Commons.Mechanics.Quest.WorldSide.Abstractions;
using Everglow.Commons.Mechanics.Quest.WorldSide.Objectives;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace Everglow.UnitTests.Function.QuestSystem;

[TestClass]
[DoNotParallelize]
public class NPCQuestIconTest
{
	private NPC? oldSample;
	private bool oldServer;
	private readonly NamedNPC namedNPC = new();

	[TestInitialize]
	public void Initialize()
	{
		Program.SavePath = string.Empty;
		oldServer = Main.dedServ;
		Main.dedServ = true;
		ContentSamples.NpcsByNetId.TryGetValue(NPCID.Guide, out oldSample);
		var sample = new NPC();
		typeof(NPC).GetProperty(nameof(NPC.ModNPC))!.SetValue(sample, namedNPC);
		ContentSamples.NpcsByNetId[NPCID.Guide] = sample;
	}

	[TestCleanup]
	public void Cleanup()
	{
		Main.dedServ = oldServer;
		if (oldSample is null)
		{
			ContentSamples.NpcsByNetId.Remove(NPCID.Guide);
		}
		else
		{
			ContentSamples.NpcsByNetId[NPCID.Guide] = oldSample;
		}
	}

	[TestMethod]
	public void ExistingObjectiveIconsFollowTypeNameChangesUnlessTooltipIsExplicit()
	{
		var playerIcon = new TalkNPCObjective(NPCID.Guide).GetObjectiveIcons().Single();
		var worldIcon = new WorldTalkObjective(NPCID.Guide).GetObjectiveIcons().Single();
		var custom = NPCQuestIcon.Create(NPCID.Guide, "Quest hint");

		foreach (string name in new[] { "Guide", "向导" })
		{
			namedNPC.DisplayedName = name;
			Assert.AreEqual(name, playerIcon.Tooltip);
			Assert.AreEqual(name, worldIcon.Tooltip);
			Assert.AreEqual("Quest hint", custom.Tooltip);
		}
	}

	[TestMethod]
	public void PlayerRefreshUpdatesNpcTypeWithoutChangingPreviousView()
	{
		var quest = new PlayerQuest();
		var talk = new TestTalk(NPCID.Guide);
		quest.Objectives.AddParallel(talk, new TestTalk(NPCID.Guide));
		var first = PlayerQuestViewAdapter.Create(quest);

		talk.NPCType = NPCID.Merchant;
		var changed = PlayerQuestViewAdapter.Create(quest);

		Assert.AreEqual((int)NPCID.Guide, ((NPCQuestIcon)first.Icons[0]).NPCType);
		Assert.AreEqual((int)NPCID.Merchant, ((NPCQuestIcon)changed.Icons[0]).NPCType);
		Assert.AreEqual((int)NPCID.Guide, ((NPCQuestIcon)changed.Icons[1]).NPCType);
	}

	[TestMethod]
	public void WorldRefreshKeepsNpcAndUpdatesItemWithoutChangingPreviousView()
	{
		var quest = new WorldQuest();
		var objective = new TestDelivery();
		quest.Objectives.Add(objective);
		var first = WorldQuestViewAdapter.Create(quest);

		objective.ItemType = ItemID.StoneBlock;
		var changed = WorldQuestViewAdapter.Create(quest);

		Assert.AreEqual((int)NPCID.Guide, ((NPCQuestIcon)changed.Icons[0]).NPCType);
		Assert.AreEqual((int)ItemID.Wood, ((ItemQuestIcon)first.Icons[1]).ItemType);
		Assert.AreEqual((int)ItemID.StoneBlock, ((ItemQuestIcon)changed.Icons[1]).ItemType);
	}

	private sealed class PlayerQuest : PlayerQuestBase
	{
	}

	private sealed class WorldQuest : WorldQuestBase
	{
	}

	private sealed class TestTalk(int type) : TalkNPCObjective(type)
	{
		public override string GetObjectiveText() => string.Empty;
	}

	private sealed class TestDelivery() : WorldTalkObjective(NPCID.Guide)
	{
		public int ItemType { get; set; } = ItemID.Wood;

		public override string GetObjectiveText() => string.Empty;

		public override IEnumerable<QuestIconBase> GetObjectiveIcons() =>
			[.. base.GetObjectiveIcons(), ItemQuestIcon.Create(ItemType)];
	}

	private sealed class NamedNPC : ModNPC
	{
		public string DisplayedName { get; set; } = string.Empty;

		public override void ModifyTypeName(ref string typeName) => typeName = DisplayedName;
	}
}
