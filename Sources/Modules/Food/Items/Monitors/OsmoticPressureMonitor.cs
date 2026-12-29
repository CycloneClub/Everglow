using Everglow.Food.InfoDisplays;

namespace Everglow.Food.Items.Monitors;

public class OsmoticPressureMonitor : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Accessories;

	public override void SetDefaults()
	{
		Item.value = Item.buyPrice(gold: 5);
		Item.rare = ItemRarityID.Green;
		Item.accessory = true;
	}

	public override void UpdateInventory(Player player)
	{
		ThirstystateInfoDisplayplayer ThirstystateInfo = player.GetModPlayer<ThirstystateInfoDisplayplayer>();
		ThirstystateInfo.AccOsmoticPressureMonitor = true;
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		ThirstystateInfoDisplayplayer ThirstystateInfo = player.GetModPlayer<ThirstystateInfoDisplayplayer>();
		ThirstystateInfo.AccOsmoticPressureMonitor = true;
	}

	public override void AddRecipes()
	{
		CreateRecipe()
			.AddIngredient(ItemID.Wire, 10)
			.AddIngredient(ItemID.Glass, 20)
			.AddRecipeGroup(RecipeGroupID.IronBar, 10)
			.AddTile(TileID.HeavyWorkBench)
			.Register();
	}
}
