using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;
using Terraria.DataStructures;
using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class TownSupplyCrate : ModTile
{
	// 原版匣子图集的第 0 样式是木匣。
	public override string Texture => $"Terraria/Images/Tiles_{TileID.FishingCrate}";

	internal static Color Tint(Color color) => new(color.ToVector4() * new Vector4(0.52f, 1f, 0.92f, 1f));

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
	{
		drawData.finalColor = Tint(drawData.finalColor);
	}

	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileSolidTop[Type] = true;
		Main.tileTable[Type] = true;
		DustType = DustID.WoodFurniture;

		TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.FishingCrate, 0));
		TileObjectData.addTile(Type);

		AddMapEntry(Tint(new Color(158, 112, 70)), ModContent.GetInstance<TownSupplyCrate_Item>().DisplayName);
	}
}
