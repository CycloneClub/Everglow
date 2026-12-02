using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.LampWood;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest;
using static Everglow.Yggdrasil.WorldGeneration.YggdrasilWorldGeneration;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Tools.Developer;

public class BoneAndPlatformCreate : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Tools;

	public override void SetDefaults()
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<GreenRelicSpiralStairs_Tile_Top>());
	}

	public override void HoldItem(Player player)
	{
		Item.DefaultToPlaceableTile(ModContent.TileType<GreenRelicSpiralStairs_Tile_Top>());
	}
}
