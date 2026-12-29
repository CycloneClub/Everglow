using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Ores;
using Terraria.GameContent.ItemDropRules;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

internal static class TownCrateLoot
{
	public static void AddMaterials(ItemLoot itemLoot)
	{
		// 独立判定，避免稀释各区域匣原有的奖励。
		itemLoot.Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<Eldamber>(), 5, 2, 4));
		itemLoot.Add(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<CyanVineOre>(), 5, 5, 10));

		var afterKingJellyBall = new LeadingConditionRule(new DownedKingJellyBallCondition());
		afterKingJellyBall.OnSuccess(ItemDropRule.NotScalingWithLuck(ModContent.ItemType<TwilightCrystal>(), 5, 1, 2));
		itemLoot.Add(afterKingJellyBall);
	}

	private sealed class DownedKingJellyBallCondition : IItemDropRuleCondition
	{
		public bool CanDrop(DropAttemptInfo info) => YggdrasilWorldSystem.DownedKingJellyBall;

		public bool CanShowItemDropInUI() => YggdrasilWorldSystem.DownedKingJellyBall;

		public string GetConditionDescription() => null;
	}
}
