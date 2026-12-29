using Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class UltimateConvenientRackTree_Item : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Placeables;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<UltimateConvenientRackTree_Root>());
		Item.width = 16;
		Item.height = 16;
		Item.value = 1440000;
	}
}
