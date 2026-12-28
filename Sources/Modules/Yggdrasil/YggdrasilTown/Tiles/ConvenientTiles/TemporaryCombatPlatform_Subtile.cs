using Everglow.Commons.VFX.Scene;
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

	/// <summary>检查单侧可达长度，补回已铺范围内的空格，并在第一个障碍前停止。</summary>
	internal static int ScanArm(Point center, int direction, int limit, int placed)
	{
		int segmentType = ModContent.TileType<TemporaryCombatPlatform_Subtile>();
		for (int distance = 1; distance <= limit; distance++)
		{
			int x = center.X + direction * distance;
			if (!WorldGen.InWorld(x, center.Y, 1))
			{
				return distance - 1;
			}
			var tile = Main.tile[x, center.Y];
			if (tile.HasTile)
			{
				if (distance > placed || tile.TileType != segmentType || tile.TileFrameX != center.X
					|| (tile.TileFrameY == 18) != (distance == 1))
				{
					return distance - 1;
				}
			}
			else if (distance <= placed)
			{
				if (!TryPlaceSegment(tile, segmentType, center.X, distance))
				{
					return distance - 1;
				}
				if (Main.netMode == NetmodeID.Server && Netplay.HasClients)
				{
					NetMessage.SendTileSquare(-1, x, center.Y);
				}
			}
		}
		return limit;
	}

	internal static void UpdateArm(Point center, int direction, ref int placed, int target)
	{
		if (target == placed)
		{
			return;
		}
		int segmentType = ModContent.TileType<TemporaryCombatPlatform_Subtile>();
		int previous = placed;
		while (placed < target)
		{
			int distance = placed + 1;
			var tile = Main.tile[center.X + direction * distance, center.Y];
			if (!TryPlaceSegment(tile, segmentType, center.X, distance))
			{
				break;
			}
			placed = distance;
		}
		while (placed > target)
		{
			var tile = Main.tile[center.X + direction * placed, center.Y];
			if (tile.HasTile && tile.TileType == segmentType && tile.TileFrameX == center.X)
			{
				tile.TileType = TileID.Dirt;
				tile.ClearTile();
			}
			placed--;
		}
		if (previous != placed && Main.netMode == NetmodeID.Server && Netplay.HasClients)
		{
			int firstChanged = Math.Min(previous, placed) + 1;
			int lastChanged = Math.Max(previous, placed);
			int x = center.X + (direction < 0 ? -lastChanged : firstChanged);
			NetMessage.SendTileSquare(-1, x, center.Y, lastChanged - firstChanged + 1, 1);
		}
	}

	private static bool TryPlaceSegment(Tile tile, int segmentType, int centerX, int distance)
	{
		if (tile.HasTile)
		{
			return false;
		}
		tile.TileType = (ushort)segmentType;
		// The row is implicit. Zero is reserved for rack-tree segments.
		tile.TileFrameX = (short)centerX;
		tile.TileFrameY = (short)(distance == 1 ? 18 : 0);
		tile.HasTile = true;
		return true;
	}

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
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			return;
		}
		var tile = Main.tile[i, j];
		if (tile.TileFrameX == 0 && tile.TileFrameY == 18)
		{
			var tileLeft = TileUtils.SafeGetTile(i - 1, j);
			var tileRight = TileUtils.SafeGetTile(i + 1, j);
			if (tileRight.HasTile && tileRight.TileType == Type && tileRight.TileFrameX == 0)
			{
				if (!tileLeft.HasTile || !ValidPlatformCenterTileTypes.Contains(tileLeft.TileType))
				{
					RemoveTile(i, j);
					tileRight.TileFrameY = 18;
				}
			}
			if (tileLeft.HasTile && tileLeft.TileType == Type && tileLeft.TileFrameX == 0)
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
		var tile = Main.tile[i, j];
		int centerX = tile.TileFrameX;
		// A visible span either has an end on screen or crosses the middle of the viewport.
		if (centerX > 0 && WorldGen.InWorld(centerX, j, 1) && WorldGen.InWorld(i, j, 1))
		{
			var left = Main.tile[i - 1, j];
			var right = Main.tile[i + 1, j];
			if (i == (int)((Main.screenPosition.X + Main.screenWidth * 0.5f) / 16)
				|| !left.HasTile || left.TileType != Type || !right.HasTile || right.TileType != Type)
			{
				var center = Main.tile[centerX, j];
				if (center.HasTile && ValidPlatformCenterTileTypes.Contains(center.TileType))
				{
					SceneVFXSystem.EnsureScene(centerX, j);
				}
			}
		}
		MinPick = int.MaxValue;
		if (Commons.Utilities.AdministratorMode.Enabled)
		{
			MinPick = 0;
			tile.IsTileInvisible = true;
			Vector2 zero = new Vector2(Main.offScreenRange, Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			var frame = new Rectangle(0, tile.TileFrameY, 16, 16);
			spriteBatch.Draw(ModAsset.TemporaryCombatPlatform_Subtile.Value, new Vector2(i, j) * 16 - Main.screenPosition + zero, frame, Color.White, 0, new Vector2(0), 1f, SpriteEffects.None, 0);
		}
		return false;
	}
}
