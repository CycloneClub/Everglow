namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

public class UltimateConvenientRackTree_Joint : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileLighted[Type] = false;
		Main.tileFrameImportant[Type] = false;
		Main.tileSolidTop[Type] = false;
		Main.tileSolid[Type] = false;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = false;
		Main.tileRope[Type] = true;
		DustType = DustID.Rope;
	}

	public override bool RightClick(int i, int j)
	{
		Tile tile = Main.tile[i, j];
		if (tile.TileFrameY == 0)
		{
			tile.TileFrameY = 18;
			return true;
		}
		if (tile.TileFrameY == 18)
		{
			tile.TileFrameY = 0;
			return true;
		}
		return false;
	}

	public override void NearbyEffects(int i, int j, bool closer)
	{
		var tile = Main.tile[i, j];
		var tileBottom = TileUtils.SafeGetTile(i, j + 1);
		if (!tileBottom.HasTile || (!SkyScrapingRope_Subtile.ValidRopeBottomTileTypes.Contains(tileBottom.TileType) && tileBottom.TileType != ModContent.TileType<SkyScrapingRope_Subtile>()))
		{
			tile.HasTile = false;
			tile.TileType = TileID.Dirt;
			tile.ClearTile();
		}
		base.NearbyEffects(i, j, closer);
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) => false;
}
