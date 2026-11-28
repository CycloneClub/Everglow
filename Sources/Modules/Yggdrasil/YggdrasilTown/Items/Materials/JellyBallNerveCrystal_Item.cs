using Everglow.Yggdrasil.YggdrasilTown.Tiles;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Materials;

public class JellyBallNerveCrystal_Item : ModItem
{
	public override string LocalizationCategory => LocalizationUtils.Categories.Materials;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<JellyBallNerveCrystal>());
		Item.width = 22;
		Item.height = 22;
	}
}
