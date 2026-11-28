using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Terraria.ID;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class JellyBallFat_SlimeGel_Transformer_Item : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Placeables;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<JellyBallFat_SlimeGel_Transformer>());
		Item.width = 30;
		Item.height = 30;
	}

	public override void AddRecipes()
	{
		int transformerTile = ModContent.TileType<JellyBallFat_SlimeGel_Transformer>();
		int jellyBallCube = ModContent.ItemType<JellyBallCube>();

		Recipe.Create(ItemID.Gel)
			.AddIngredient(jellyBallCube)
			.AddTile(transformerTile)
			.Register();

		Recipe.Create(jellyBallCube)
			.AddIngredient(ItemID.Gel)
			.AddTile(transformerTile)
			.Register();
	}
}
