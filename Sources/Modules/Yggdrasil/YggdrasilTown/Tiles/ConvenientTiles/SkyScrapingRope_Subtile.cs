using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

public class SkyScrapingRope_Subtile : ModTile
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

		AddMapEntry(new Color(99, 73, 49));
		MinPick = int.MaxValue;

		ValidRopeBottomTileTypes = new List<int>();
		ValidRopeBottomTileTypes.Add(ModContent.TileType<SkyScrapingRope_Alpha>());
		ValidRopeBottomTileTypes.Add(ModContent.TileType<SkyScrapingRope_Beta>());
		ValidRopeBottomTileTypes.Add(ModContent.TileType<UltimateConvenientRackTree_Root>());
		ValidRopeBottomTileTypes.Add(ModContent.TileType<UltimateConvenientRackTree_Joint>());
	}

	public static List<int> ValidRopeBottomTileTypes = new List<int>();

	public override void PlaceInWorld(int i, int j, Item item)
	{
		var tile = Main.tile[i, j];
		tile.IsTileInvisible = true;
	}

	public override void PostSetDefaults() => Main.tileNoSunLight[Type] = false;

	public override void NumDust(int i, int j, bool fail, ref int num) => num = 0;

	public override bool CanKillTile(int i, int j, ref bool blockDamaged) => Commons.Utilities.AdministratorMode.Enabled;

	public override bool CanExplode(int i, int j) => Commons.Utilities.AdministratorMode.Enabled;

	public override void NearbyEffects(int i, int j, bool closer)
	{
		var tile = Main.tile[i, j];
		var tileBottom = TileUtils.SafeGetTile(i, j + 1);
		if (!tileBottom.HasTile || (!ValidRopeBottomTileTypes.Contains(tileBottom.TileType) && tileBottom.TileType != Type))
		{
			tile.HasTile = false;
			tile.TileType = TileID.Dirt;
			tile.ClearTile();
		}
		base.NearbyEffects(i, j, closer);
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		if (!Commons.Utilities.AdministratorMode.Enabled)
		{
			noBreak = true;
		}
		return base.TileFrame(i, j, ref resetFrame, ref noBreak);
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		MinPick = int.MaxValue;
		if (Commons.Utilities.AdministratorMode.Enabled)
		{
			MinPick = 0;
			var tile = Main.tile[i, j];
			tile.IsTileInvisible = true;
			Vector2 zero = new Vector2(Main.offScreenRange, Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			var frame = new Rectangle(tile.TileFrameX, tile.TileFrameY, 16, 16);
			spriteBatch.Draw(ModAsset.SkyScrapingRope_Subtile.Value, new Vector2(i, j) * 16 - Main.screenPosition + zero, frame, Color.White, 0, new Vector2(0), 1f, SpriteEffects.None, 0);
		}
		return false;
	}
}
