using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Terraria.GameContent.ItemDropRules;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class TownSupplyCrate_Item : ModItem
{
	public override string LocalizationCategory => Commons.Utilities.LocalizationUtils.Categories.Placeables;

	public override string Texture => $"Terraria/Images/Item_{ItemID.WoodenCrate}";

	public override Color? GetAlpha(Color lightColor) => TownSupplyCrate.Tint(lightColor);

	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 10;
		ItemID.Sets.IsFishingCrate[Type] = true;
	}

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<TownSupplyCrate>());
		Item.width = 12;
		Item.height = 12;
		Item.rare = ItemRarityID.Blue;
		Item.value = Item.sellPrice(silver: 5);
	}

	public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
	{
		itemGroup = ContentSamples.CreativeHelper.ItemGroup.Crates;
	}

	public override bool CanRightClick() => true;

	public override void ModifyItemLoot(ItemLoot itemLoot)
	{
		itemLoot.Add(new OneFromRulesRule(
			1,
			ItemDropRule.Common(ItemID.HealingPotion, 1, 3, 6),
			ItemDropRule.Common(ItemID.ManaPotion, 1, 3, 6),
			ItemDropRule.Common(ItemID.JourneymanBait, 1, 2, 4),
			ItemDropRule.Common(ItemID.Rope, 1, 30, 60)));
		itemLoot.Add(ItemDropRule.Common(ItemID.SilverCoin, 3, 10, 30));
		TownCrateLoot.AddMaterials(itemLoot);
	}
}
