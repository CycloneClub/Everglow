using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class TemporaryCombatPlatform_Beta_Item : ModItem
{
	public override string LocalizationCategory => LocalizationUtils.Categories.Placeables;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<TemporaryCombatPlatform_Beta>());
		Item.width = 30;
		Item.height = 14;
		Item.value = 260000;
	}

	public override void AddRecipes()
	{
		Recipe recipe = CreateRecipe();
		recipe.AddIngredient(ModContent.ItemType<TemporaryCombatPlatform_Alpha_Item>(), 4);
		recipe.AddIngredient(ModContent.ItemType<CyanVineBar>(), 36);
		recipe.AddTile(TileID.Anvils);
		recipe.Register();
	}
}
