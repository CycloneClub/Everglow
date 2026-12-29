using Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class SkyScrapingRope_Beta_Item : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Placeables;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<SkyScrapingRope_Beta>());
		Item.width = 16;
		Item.height = 16;
		Item.value = 240000;
	}
}
