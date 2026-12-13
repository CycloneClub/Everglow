using Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class TemporaryCombatPlatform_Alpha_Item : ModItem
{
	public override string LocalizationCategory => LocalizationUtils.Categories.Placeables;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<TemporaryCombatPlatform_Alpha>());
		Item.width = 30;
		Item.height = 14;
		Item.value = 80000;
	}
}
