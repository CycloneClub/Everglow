namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class NylonRope_Item : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Placeables;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.NylonRope>());
		Item.width = 16;
		Item.height = 16;
		Item.value = 3;
		Item.maxStack = Item.CommonMaxStack;
	}
}
