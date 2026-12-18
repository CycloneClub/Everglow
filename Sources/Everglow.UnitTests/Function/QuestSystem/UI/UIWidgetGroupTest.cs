using System.Reflection;
using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Everglow.Commons.Mechanics.Quest.UI.UIElements;
using Terraria;
using Terraria.ID;

namespace Everglow.UnitTests.Function.QuestSystem;

[TestClass]
[DoNotParallelize]
public class UIWidgetGroupTest
{
	private bool oldServer;

	[TestInitialize]
	public void Initialize()
	{
		Program.SavePath = string.Empty;
		oldServer = Main.dedServ;
		Main.dedServ = true;
	}

	[TestCleanup]
	public void Cleanup() => Main.dedServ = oldServer;

	[TestMethod]
	public void NpcPreviewBelongsToEachSlotAndSurvivesOnlyMatchingRefreshes()
	{
		var group = new UIWidgetGroup();
		var guide = NPCQuestIcon.Create(NPCID.Guide);
		group.SetIcons([guide, guide]);
		var first = Preview(group, 0);
		var second = Preview(group, 1);
		Assert.IsNotNull(first);
		Assert.IsNotNull(second);
		Assert.AreNotSame(first, second);

		group.SetIcons([NPCQuestIcon.Create(NPCID.Guide, "Updated"), NPCQuestIcon.Create(NPCID.Merchant)]);
		Assert.AreSame(first, Preview(group, 0));
		Assert.AreNotSame(second, Preview(group, 1));

		group.SetIcons([ItemQuestIcon.Create(ItemID.Wood)]);
		Assert.IsNull(Preview(group, 0));
		Assert.HasCount(1, group.ChildrenElements);
	}

	[TestMethod]
	public void SwitchingQuestsDoesNotCarryPreviewStateAcrossDetails()
	{
		var group = new UIWidgetGroup();
		var guide = NPCQuestIcon.Create(NPCID.Guide);
		group.SetIcons([guide]);
		var preview = Preview(group, 0);

		group.SetIcons([]);
		Assert.IsFalse(group.IsVisible);
		Assert.IsEmpty(group.ChildrenElements);
		group.SetIcons([guide]);
		Assert.AreNotSame(preview, Preview(group, 0));
	}

	// 无图形设备时，用槽位持有的预览实例验证动画的生命周期。
	private static object? Preview(UIWidgetGroup group, int index)
	{
		var slot = group.ChildrenElements[index];
		return slot.GetType().GetField("_preview", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(slot);
	}
}
