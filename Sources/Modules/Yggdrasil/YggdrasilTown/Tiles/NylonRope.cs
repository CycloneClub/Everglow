using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class NylonRope : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileLighted[Type] = false;
		Main.tileFrameImportant[Type] = true;
		Main.tileSolidTop[Type] = false;
		Main.tileSolid[Type] = false;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = true;
		DustType = DustID.Rope;
		MinPick = 0;

		TileObjectData.newTile.CoordinateHeights = new[] { 16 };
		TileObjectData.newTile.CoordinateWidth = 16;
		TileObjectData.newTile.CoordinatePadding = 0;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.StyleMultiplier = 1;
		TileObjectData.newTile.StyleWrapLimit = 1;
		TileObjectData.newTile.UsesCustomCanPlace = false;
		TileObjectData.newTile.LavaDeath = true;
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(100, 100, 100));
	}

	public override bool CanExplode(int i, int j) => true;
}
