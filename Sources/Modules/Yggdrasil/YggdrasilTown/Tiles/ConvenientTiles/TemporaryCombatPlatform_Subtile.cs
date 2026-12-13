using Terraria.Localization;
using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

public class TemporaryCombatPlatform_Subtile : ModTile
{
	public override void SetStaticDefaults()
	{
		// Properties
		Main.tileLighted[Type] = true;
		Main.tileFrameImportant[Type] = true;
		Main.tileSolidTop[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileTable[Type] = true;
		Main.tileLavaDeath[Type] = true;
		TileID.Sets.Platforms[Type] = true;
		TileID.Sets.DisableSmartCursor[Type] = true;

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
		AddMapEntry(new Color(0, 14, 175));

		DustType = DustID.Torch;
		AdjTiles = new int[] { TileID.Platforms };

		// Placement
		TileObjectData.newTile.CoordinateHeights = new[] { 16 };
		TileObjectData.newTile.CoordinateWidth = 16;
		TileObjectData.newTile.CoordinatePadding = 2;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.StyleMultiplier = 27;
		TileObjectData.newTile.StyleWrapLimit = 27;
		TileObjectData.newTile.UsesCustomCanPlace = false;
		TileObjectData.newTile.LavaDeath = true;
		TileObjectData.addTile(Type);

		LocalizedText name = CreateMapEntryName();
		AddMapEntry(new Color(96, 96, 96), name);
		MinPick = int.MaxValue;

		ValidPlatformCenterTileTypes = new List<int>();
		ValidPlatformCenterTileTypes.Add(ModContent.TileType<TemporaryCombatPlatform_Alpha>());
		ValidPlatformCenterTileTypes.Add(ModContent.TileType<TemporaryCombatPlatform_Beta>());
		ValidPlatformCenterTileTypes.Add(ModContent.TileType<UltimateConvenientRackTree_Joint>());
	}

	public static List<int> ValidPlatformCenterTileTypes = new List<int>();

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
		if (tile.TileFrameY == 18)
		{
			var tileLeft = TileUtils.SafeGetTile(i - 1, j);
			var tileRight = TileUtils.SafeGetTile(i + 1, j);
			if (tileRight.HasTile && tileRight.TileType == Type)
			{
				if (!tileLeft.HasTile || !ValidPlatformCenterTileTypes.Contains(tileLeft.TileType))
				{
					RemoveTile(i, j);
					tileRight.TileFrameY = 18;
				}
			}
			if (tileLeft.HasTile && tileLeft.TileType == Type)
			{
				if (!tileRight.HasTile || !ValidPlatformCenterTileTypes.Contains(tileRight.TileType))
				{
					RemoveTile(i, j);
					tileLeft.TileFrameY = 18;
				}
			}
			if (!tileLeft.HasTile && !tileRight.HasTile)
			{
				RemoveTile(i, j);
			}
		}
		base.NearbyEffects(i, j, closer);
	}

	public void RemoveTile(int i, int j)
	{
		var tile = Main.tile[i, j];
		tile.HasTile = false;
		tile.TileType = TileID.Dirt;
		tile.ClearTile();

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
			spriteBatch.Draw(ModAsset.TemporaryCombatPlatform_Subtile.Value, new Vector2(i, j) * 16 - Main.screenPosition + zero, frame, Color.White, 0, new Vector2(0), 1f, SpriteEffects.None, 0);
		}
		return false;
	}
}
