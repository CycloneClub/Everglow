using Everglow.Commons.TileHelper;
using Everglow.Yggdrasil.Common.Tiles;
using Everglow.Yggdrasil.KelpCurtain.Walls;
using Everglow.Yggdrasil.YggdrasilTown.Items.Accessories;
using Everglow.Yggdrasil.YggdrasilTown.Items.Ammos;
using Everglow.Yggdrasil.YggdrasilTown.Items.Fishing.FishingRods;
using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Everglow.Yggdrasil.YggdrasilTown.Items.Miscs;
using Everglow.Yggdrasil.YggdrasilTown.Items.Pets;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Furniture.TwilightForest;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Ores;
using Everglow.Yggdrasil.YggdrasilTown.Items.Potions;
using Everglow.Yggdrasil.YggdrasilTown.Items.Tools;
using Everglow.Yggdrasil.YggdrasilTown.Items.Tools.Developer;
using Everglow.Yggdrasil.YggdrasilTown.Items.Weapons;
using Everglow.Yggdrasil.YggdrasilTown.Items.Weapons.TwilightForest;
using Everglow.Yggdrasil.YggdrasilTown.Liquids;
using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.CyanVine;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.LampWood;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.LampWood.Furniture;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest.Furnitures;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest.RoomScenes;
using Everglow.Yggdrasil.YggdrasilTown.Walls;
using Everglow.Yggdrasil.YggdrasilTown.Walls.TwilightForest;
using ModLiquidLib.ModLoader;
using ReLogic.Utilities;
using Terraria.Localization;
using static Everglow.Commons.Utilities.TileUtils;
using static Everglow.Yggdrasil.WorldGeneration.YggdrasilWorldGeneration;
using EldamberItem = Everglow.Yggdrasil.YggdrasilTown.Items.Materials.Eldamber;

namespace Everglow.Yggdrasil.WorldGeneration;

public partial class YggdrasilTownGeneration
{
	private const int MineRoofStartX = 20;
	private const int MineRoofBottomOffset = 800;
	private const int MineRoofWidth = 1100;
	private const int MineRoofHeight = 490;
	private const int LampWoodFoundationDepth = 5;

	// 湖床与天穹镇之间预留 50 格厚的隔水层。
	internal static int TownTop => Layer1To2BoundaryY + 50;

	private static int DomeBottom => Main.maxTilesY - 1800;

	public static void BuildYggdrasilTown()
	{
		var pillars = new List<Point>();
		var mines = new List<Point>();
		Initialize();
		EnsureDomeRoof();
		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.BarkCliffs");

		PlaceRectangleAreaOfBlock(20, Main.maxTilesY - 350, 155, Main.maxTilesY, ModContent.TileType<StoneScaleWood>());
		PlaceRectangleAreaOfBlock(Main.maxTilesX - 155, Main.maxTilesY - 350, Main.maxTilesX - 20, Main.maxTilesY, ModContent.TileType<StoneScaleWood>());
		PlaceRectangleAreaOfBlock(0, Main.maxTilesY - 350, Main.maxTilesX, Main.maxTilesY, ModContent.TileType<StoneScaleWood>());

		PlaceRectangleAreaOfWall(20, Main.maxTilesY - 350, 155, Main.maxTilesY, ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>());
		PlaceRectangleAreaOfWall(Main.maxTilesX - 155, Main.maxTilesY - 350, Main.maxTilesX - 20, Main.maxTilesY, ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>());
		PlaceRectangleAreaOfWall(0, Main.maxTilesY - 300, Main.maxTilesX, Main.maxTilesY, ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>());

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.MidnightBayou");
		BuildMidnightBayou();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.GiantPillars");

		BuildGiantYggdrasilPosts(pillars);

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.TwilightRelic");
		BuildTwilightRelic();

		BuildForests();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.HeavenlyPortal");
		BuildHeavenlyPortal();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.MainTown");
		BuildMainTown();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.TangledSubmine");
		BuildTangledSubmine(mines);

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.AccessoryStructures");
		BuildMainTown_AccessoryStructure();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.StoneCage");
		BuildStoneCageOfChallenges();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.JellyBallHotbed");
		BuildJellyBallHotbed();

		// Scatter ore after structures have registered their protected footprints.
		GenerateAmberVeins();
		GenerateTownManaSpringDeposits();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.SmoothTerrain");

		SmoothYggdrasilTown();

		ClearTownWater();
		SettleLiquids();
		FillTownPools(pillars, mines);
	}

	// public static int AzureGrottoCenterX;
	public static Vector2 TwilightRelicCenter = new Vector2(1050, 20000);

	public static Vector2 LifeLampWoodRootPos => new Vector2(Main.maxTilesX - 100, Main.maxTilesY - 560);

	public static Point YggdrasilTownTopLeft => GetMineTownBounds().Location;

	public static List<int> TwilightBonusList;
	public static List<int> VanillaJuniorGems;

	public static List<YggdrasilWorld.TwilightBubble> TwilightBubbles => YggdrasilWorld.TwilightBubbles;

	/// <summary>
	/// 初始化
	/// </summary>
	public static void Initialize()
	{
		TwilightBonusList = new List<int>
		{
			ModContent.ItemType<BloodTearCrystalCrown>(),
			ModContent.ItemType<CelesteStoneWaistPendant>(),
			ModContent.ItemType<CyanVineRing>(),
			ModContent.ItemType<SpikedParma>(),
			ModContent.ItemType<DarkMassacreDagger>(),
			ModContent.ItemType<AmberFlowerHook>(),
		};
		AddTwilightLegacyBonusContain(TwilightBonusList, 14);
		VanillaJuniorGems = new List<int>()
		{
			ItemID.Ruby,
			ItemID.Diamond,
			ItemID.Amber,
			ItemID.Sapphire,
			ItemID.Topaz,
			ItemID.Amethyst,
			ItemID.Emerald,
		};
	}

	/// <summary>
	/// 黑沉沼泽
	/// </summary>
	public static void BuildMidnightBayou()
	{
		Point center = new Point(1400, Main.maxTilesY - 360);
		int radious = 300;

		// 沼泽本体
		for (int x = (int)(center.X - radious * 1.5); x < (int)(center.X + radious * 1.5); x++)
		{
			for (int y = center.Y - 60; y < center.Y + radious; y++)
			{
				Tile tile = SafeGetTile(x, y);
				float color = PerlinPixel2[Math.Clamp((int)(x - center.X + radious * 1.5f) / 3, 0, 1024), Math.Clamp((y - center.Y + radious) / 2, 0, 1024)] / 255f;
				float distance = new Vector2((x - center.X) * 0.6667f, y - center.Y).Length() / 200f;
				if (color + distance > 1.5f)
				{
					tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
					tile.HasTile = true;
					if (color + distance > 1.6f)
					{
						tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
					}
				}
				else
				{
					tile.ClearEverything();
				}
				if (y > center.Y + 30)
				{
					if (!tile.HasTile && tile.LiquidAmount == 0)
					{
						tile.LiquidType = LiquidLoader.LiquidType<DarkSludgeLiquid>();
						tile.LiquidAmount = byte.MaxValue;
					}
				}
			}
		}

		// 确定左右界限
		// if (AzureGrottoCenterX > 600)
		// {
		// deltaX = -40;
		// }
		int leftBound = 1250;
		int rightBound = 1440;
		int startY = Main.maxTilesY - 368;
		KillRectangleAreaOfTile(leftBound, startY - 10, rightBound, startY);

		// 源晶塔
		// PlaceFrameImportantTiles(1395, startY - 37, 8, 12, ModContent.TileType<OriginPylon>());
		PlaceFrameImportantTiles(1257, startY, 3, 1, ModContent.TileType<StoneBridgeTile>(), 0, 18);
		PlaceFrameImportantTiles(1253, startY + 7, 7, 1, ModContent.TileType<StoneBridgeTile>(), 36, 36);
		for (int x = leftBound + 5; x < rightBound - 5; x++)
		{
			if (x % 20 == 0)
			{
				PlaceFrameImportantTiles(x, startY, 20, 1, ModContent.TileType<StoneBridgeTile>(), 0, 0);

				PlaceFrameImportantTiles(x, startY + 7, 20, 1, ModContent.TileType<StoneBridgeTile>(), 36, 36);
			}
		}
		PlaceFrameImportantTiles(1440, startY, 8, 1, ModContent.TileType<StoneBridgeTile>(), 0, 54);

		PlaceFrameImportantTiles(1440, startY - 3, 4, 3, ModContent.TileType<DilapidatedDangerSigns4x3>(), 0, 0);

		PlaceFrameImportantTiles(1440, startY + 7, 12, 1, ModContent.TileType<StoneBridgeTile>(), 36, 36);

		PlaceFrameImportantTiles(1470, startY + 7, 16, 1, ModContent.TileType<StoneBridgeTile>(), 0, 72);

		for (int k = 0; k < 6; k++)
		{
			int x = GenRand.Next(leftBound + 5, rightBound - 5);
			int y = startY + 6;
			int count = 0;
			while (!CanPlaceMultiAtTopTowardsUpRight(x, y, 2, 2))
			{
				x = GenRand.Next(leftBound + 5, rightBound - 5);
				count++;
				if (count >= 100)
				{
					break;
				}
			}
			WorldGen.PlaceChest(x, y, (ushort)ModContent.TileType<StoneBridge_Chest>());
			WorldGenMisc.TryFillChest(x, y, BridgeChestContents());
		}

		for (int k = 0; k < 54; k++)
		{
			int x = GenRand.Next(leftBound + 5, rightBound - 5);
			int y = startY + 7;
			if (GenRand.NextBool())
			{
				y = startY;
			}
			int count = 0;
			while (!CanPlaceStoneBridgePot(x, y))
			{
				x = GenRand.Next(leftBound + 5, rightBound - 5);
				count++;
				if (count >= 100)
				{
					break;
				}
			}
			if (!CanPlaceStoneBridgePot(x, y))
			{
				continue;
			}
			PlaceFrameImportantTilesAbove(x, y, 1, 2, ModContent.TileType<StoneBridge_Pot>(), GenRand.Next(5) * 18);
		}
	}

	/// <summary>
	/// 巨型天穹石柱
	/// </summary>
	private static void BuildGiantYggdrasilPosts(List<Point> candidates)
	{
		var pillarSamples = new List<(Vector2 Center, int Radius)>();
		int x0CoordPerlin = GenRand.Next(1024);
		int y0CoordPerlin = GenRand.Next(1024);
		int roofY = TownTop;

		// 7次循环
		for (int i = 2; i < 9; i++)
		{
			Vector2 point = new Vector2(GenRand.Next(-40, 40) + i * 200, Main.maxTilesY - 460);
			int radious = GenRand.Next(50, 60);
			if (i == 3 || i == 6)
			{
				radious = (int)(radious * 2.5);
			}
			Vector2 velocity = new Vector2(0, -6).RotatedBy(GenRand.NextFloat(-0.2f, 0.2f));

			// 魔法数字特殊处理
			if (i == 2)
			{
				velocity = new Vector2(0, -6).RotatedBy(-0.3);
			}
			if (i == 8)
			{
				velocity = new Vector2(0, -6).RotatedBy(0.3);
			}
			if (i == 4)
			{
				point.X += 100;
			}
			if (i == 5)
			{
				continue;
			}
			if (i == 6)
			{
				point.X += 100;
			}
			// Keep the vein and pot searches, including their reach beyond the sampled
			// circle, inside this layer.
			const int SearchMargin = 32;
			int firstSampleY = TownTop + radious + SearchMargin;
			List<Vector2> oldPoints = new List<Vector2>();
			for (int step = 0; step < 400; step++)
			{
				point += velocity;
				if (point.Y >= firstSampleY)
				{
					oldPoints.Add(point);
					if (step % 8 == 0)
					{
						pillarSamples.Add((point, radious));
					}
				}
				if (SafeGetTile((int)(point + velocity * 30).X, (int)(point + velocity).Y).HasTile)
				{
					point -= velocity;
					velocity.X *= -1;
					point += velocity;
				}
				if (point.X < 50 || point.X > Main.maxTilesX - 50)
				{
					point -= velocity;
					velocity.X *= -1;
					point += velocity;
				}
				// 隧道制造洞穴
				if (step > 50 && point.Y >= roofY + 40)
				{
					Vector2 point2 = point - velocity * 24 + velocity.RotatedBy(GenRand.NextFloat(MathHelper.TwoPi)) * 16;
					DigPillarTunnel(point2, 1.1f);
					if (radious < 60)
					{
						point2 = point - velocity * 24 + velocity.RotatedBy(GenRand.NextFloat(MathHelper.TwoPi)) * 6;
						DigPillarTunnel(point2, 2.4f);
					}
				}

				// 通过圆面积累加堆砌出柱体
				int halfHeight = radious / 8;
				int topY = Math.Max(roofY, (int)point.Y - halfHeight);
				for (int dx = -radious; dx <= radious; dx++)
				{
					for (int y = topY; y <= (int)point.Y + halfHeight; y++)
					{
						Vector2 v0 = new Vector2(dx, y - (int)point.Y);
						int x = (int)point.X + dx;

						float aValue = GetLargeSmokeTexturePixelB(x + x0CoordPerlin, y + y0CoordPerlin) * 32f;
						if (v0.Length() < radious - aValue)
						{
							Tile tile = SafeGetTile(x, y);
							tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
							if (Math.Abs(dx) < 12)
							{
								tile.TileType = (ushort)ModContent.TileType<DarkForestSoil>();
							}
							if (v0.Length() < radious - aValue - 2)
							{
								tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
							}
							tile.HasTile = true;
						}
					}
				}
				if (topY == roofY)
				{
					break;
				}
			}
			void DigPillarTunnel(Vector2 start, float length)
			{
				float dx = GenRand.NextFloat(-1, 1);
				float dy = GenRand.NextFloat(0, 1);
				int steps = GenRand.Next(27, (int)(radious * length));
				int size = GenRand.Next(3, (int)(radious * 0.14f));
				// DigTunnel can drift up by 0.6 per step and double its radius.
				double minY = TownTop + Math.Ceiling(steps * 0.6) + size * 2 + 1;
				DigTunnel(start.X, Math.Max(start.Y, minY), dx, dy, steps, size);
			}

			GeneratePillarCyanVineOre(oldPoints, radious);
			// Sample pool positions now, after placing ore in this pillar.
			foreach (var center in oldPoints)
			{
				Vector2 offset = new Vector2(0, MathF.Sqrt(Main.rand.NextFloat(16))).RotatedByRandom(MathHelper.TwoPi) * radious;
				candidates.Add((center * 16 + offset).ToTileCoordinates());
			}
		}

		ScatterStoneBridgePotsAlongPillars(pillarSamples, 64, ModContent.TileType<StoneScaleWood>());
	}

	/// <summary>
	/// 登天石拱
	/// </summary>
	public static void BuildHeavenlyPortal()
	{
		Point center = new Point(1400, Main.maxTilesY - 360);
		int radious = 300;

		for (int x = (int)(center.X - radious * 1.5); x < (int)(center.X + radious * 1.5); x++)
		{
			for (int y = center.Y - radious; y < center.Y - 60; y++)
			{
				Tile tile = SafeGetTile(x, y);
				float color = PerlinPixel2[Math.Clamp((int)(x - center.X + radious * 1.5f) / 3, 0, 1024), Math.Clamp((y - center.Y + radious) / 2, 0, 1024)] / 255f;
				float distance = new Vector2((x - center.X) * 0.6667f, y - center.Y).Length() / 200f;
				if (color + distance is > 1.5f and < 2f)
				{
					tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
					tile.HasTile = true;
					if (color + distance > 1.6f)
					{
						tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
					}
				}
				else if (color + distance < 1.5f)
				{
					tile.ClearEverything();
				}
			}
		}
	}

	/// <summary>
	/// 千回矿道
	/// </summary>
	private static void BuildTangledSubmine(List<Point> candidates)
	{
		ushort wall = (ushort)ModContent.WallType<StoneDragonScaleWoodWall>();
		for (int x = YggdrasilTownTopLeft.X + 517; x < YggdrasilTownTopLeft.X + 706; x++)
		{
			for (int y = YggdrasilTownTopLeft.Y + 205; y < Main.maxTilesY - 300; y++)
			{
				var tile = SafeGetTile(x, y);
				if (!tile.HasTile || tile.TileType != ModContent.TileType<StoneScaleWood>() || (tile.WallType != WallID.None && tile.WallType != wall))
				{
					continue;
				}
				bool exposed = false;
				for (int dx = -1; dx <= 1 && !exposed; dx++)
				{
					for (int dy = -1; dy <= 1; dy++)
					{
						var neighbor = SafeGetTile(x + dx, y + dy);
						if (!neighbor.HasTile && neighbor.WallType == WallID.None)
						{
							exposed = true;
							break;
						}
					}
				}
				tile.WallType = exposed ? WallID.None : wall;
			}
		}

		Rectangle mineBounds = GetMineBounds(Main.maxTilesX, Main.maxTilesY);
		var huts = BuildTangledSubmineTerrain(mineBounds.Left, mineBounds.Top, mineBounds.Right, mineBounds.Bottom);
		GenerateCyanVineOre(mineBounds.Left, mineBounds.Top, mineBounds.Right, mineBounds.Bottom);
		foreach (Point hut in huts)
		{
			PlaceSubmineChest(hut, GenRand.Next(hut.X - 7, hut.X + 7));
		}

		for (int i = 0; i < 200; i++)
		{
			Point pos = new Point(Main.rand.Next(40, Main.maxTilesX / 2 + 50), Main.rand.Next(Main.maxTilesY - 700, Main.maxTilesY - 20));
			candidates.Add(pos);
		}

		Rectangle town = GetMineTownBounds();
		ScatterStoneBridgePots(
			mineBounds.Left,
			mineBounds.Right,
			mineBounds.Top,
			mineBounds.Bottom,
			72,
			tile => tile.TileType == ModContent.TileType<StoneScaleWood>() || tile.TileType == ModContent.TileType<GreyTownBrick>(),
			(x, y) => !town.Contains(x, y));
	}

	internal static Rectangle GetMineBounds(int worldWidth, int worldHeight)
	{
		return new Rectangle(40, worldHeight - 820, worldWidth / 2 + 10, 770);
	}

	internal static Rectangle GetMineTownBounds() => new(230, Main.maxTilesY - 600, 706, 275);

	internal static bool IsInTangledSubmine(Point tile)
	{
		if (!GetMineBounds(Main.maxTilesX, Main.maxTilesY).Contains(tile) || GetMineTownBounds().Contains(tile))
		{
			return false;
		}

		return tile.Y >= GetFirstMineRow(tile.X);
	}

	internal static int GetFirstMineRow(int x)
	{
		int localX = x - MineRoofStartX;
		return localX >= 0 && localX < MineRoofWidth
			? (int)MathF.Floor(Main.maxTilesY - MineRoofBottomOffset + GetMineRoofOffset(localX)) + 1
			: int.MaxValue;
	}

	/// <summary>挖掘千回矿道并布置矿道小屋。</summary>
	private static List<Point> BuildTangledSubmineTerrain(int leftX, int upY, int rightX, int downY)
	{
		float area = (downY - upY) * (rightX - leftX) / 180000f;
		Rectangle townArea = GetMineTownBounds();
		for (int x = 0; x < 110 * area; x++)
		{
			DigTangledSubmineTunnel(GenRand.NextFloat(leftX, rightX), GenRand.NextFloat(upY, downY), GenRand.NextFloat(-1, 1), GenRand.NextFloat(0, 1), GenRand.Next(27, 72), GenRand.Next(3, 7), ModContent.TileType<StoneScaleWood>(), false, ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>());
		}
		for (int x = 0; x < 30 * area; x++)
		{
			DigTangledSubmineTunnel(GenRand.NextFloat(leftX, rightX), GenRand.NextFloat(upY, downY), GenRand.NextFloat(-1, 1), GenRand.NextFloat(0, 1), GenRand.Next(27, 72), GenRand.Next(3, 7), ModContent.TileType<StoneScaleWood>(), false, ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>());
		}
		for (int x = 0; x < 30 * area; x++)
		{
			DigTangledSubmineTunnel(GenRand.NextFloat(leftX, rightX), GenRand.NextFloat(upY, downY), GenRand.NextFloat(-1, 1), GenRand.NextFloat(-1, 1), GenRand.Next(81, 144), GenRand.Next(8, 12), ModContent.TileType<StoneScaleWood>(), false, ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>());
		}
		var huts = new List<Point>();
		for (int k = 0; k < 1000 && huts.Count < 16; k++)
		{
			var point = new Point(GenRand.Next(leftX, rightX), GenRand.Next(upY, downY));
			int spaceWidth = CheckSpaceLeft(point) + CheckSpaceRight(point);
			if (spaceWidth > 10 && spaceWidth < 30 && !townArea.Contains(point))
			{
				// 避开已建小屋和暮光房间的容器，保留每间小屋的地板和门。
				if (huts.Any(hut => Math.Abs(hut.X - point.X) <= 16 && Math.Abs(hut.Y - point.Y) <= 6)
					|| !ChestSafeArea(point.X - 8, point.Y - 6, 16, 6))
				{
					continue;
				}

				PlaceRectangleAreaOfBlock(point.X - 8, point.Y - 6, point.X + 8, point.Y, ModContent.TileType<GreyTownBrick>());
				PlaceRectangleAreaOfBlock(point.X - 7, point.Y - 5, point.X + 7, point.Y - 1, -1);
				PlaceRectangleAreaOfBlock(point.X - 8, point.Y - 3, point.X + 8, point.Y - 1, -1);
				for (int doorX = point.X - 8; doorX <= point.X + 8; doorX += 16)
				{
					PlaceFrameImportantTilesAbove(doorX, point.Y, 1, 3, ModContent.TileType<LampWoodDoorClosed>());
				}
				PlaceRectangleAreaOfWall(point.X - 7, point.Y - 5, point.X + 7, point.Y - 1, ModContent.WallType<GreenCourtWall_Unsafe>());
				huts.Add(point);
				for (int i = point.X - 6; i <= point.X + 6; i += 4)
				{
					for (int j = point.Y + 1; j <= point.Y + 1000; j++)
					{
						var tile = SafeGetTile(i, j);
						if (tile.HasTile)
						{
							break;
						}
						tile.TileType = TileID.WoodenBeam;
						tile.HasTile = true;
					}
				}
			}
		}
		return huts;
	}

	private static void PlaceSubmineChest(Point hut, int preferredX)
	{
		// 15 格宽的室内有 14 个双格箱位。矿簇占位时只在本屋内顺延。
		for (int offset = 0; offset < 14; offset++)
		{
			int x = preferredX + offset;
			if (x > hut.X + 6)
			{
				x -= 14;
			}
			if (!CanPlaceMultiAtTopTowardsUpRight(x, hut.Y, 2, 2) || !WorldGen.SolidTile(x, hut.Y) || !WorldGen.SolidTile(x + 1, hut.Y))
			{
				continue;
			}

			int index = WorldGen.PlaceChest(x, hut.Y - 1, (ushort)ModContent.TileType<WoodenChest_ForestCastle>());
			if (index >= 0)
			{
				SubmineChestContents().CopyTo(Main.chest[index].item);
				return;
			}
		}
	}

	/// <summary>
	/// Dig Tangled Submine tunnels while avoiding Yggdrasil Town.
	/// </summary>
	/// <param name="x">The starting horizontal tile coordinate, clamped to the world bounds.</param>
	/// <param name="y">The starting vertical tile coordinate, clamped to the world bounds.</param>
	/// <param name="xDir"></param>
	/// <param name="yDir"></param>
	/// <param name="steps">The maximum number of tunnel-carving steps.</param>
	/// <param name="size">The initial tunnel radius in tiles, varied randomly as the tunnel advances.</param>
	/// <param name="type">The tile type that may be carved; encountering another type stops the tunnel.</param>
	/// <param name="wet">Whether to fill carved tiles to the maximum liquid amount.</param>
	/// <param name="wallType">The wall type placed in carved tiles, or -1 to leave existing walls unchanged.</param>
	/// <returns></returns>
	public static Vector2D DigTangledSubmineTunnel(double x, double y, double xDir, double yDir, int steps, int size, int type, bool wet = false, int wallType = -1)
	{
		Rectangle townArea = GetMineTownBounds();
		int embedTownDepth = 0;
		double startX = x;
		double startY = y;
		try
		{
			double xVel = 0.0;
			double yVel = 0.0;
			double checkSize = size;
			startX = Utils.Clamp(startX, checkSize + 1.0, Main.maxTilesX - checkSize - 1.0);
			startY = Utils.Clamp(startY, checkSize + 1.0, Main.maxTilesY - checkSize - 1.0);
			for (int i = 0; i < steps; i++)
			{
				for (int j = (int)(startX - checkSize); j <= startX + checkSize; j++)
				{
					for (int k = (int)(startY - checkSize); k <= startY + checkSize; k++)
					{
						if (Math.Abs(j - startX) + Math.Abs(k - startY) < checkSize * (1.0 + GenRand.Next(-10, 11) * 0.005) && j >= 20 && j < Main.maxTilesX - 20 && k >= 20 && k < Main.maxTilesY - 20)
						{
							if (j >= townArea.X && j <= townArea.X + townArea.Width && k >= townArea.Y && k <= townArea.Y + townArea.Height)
							{
								embedTownDepth++;
								Vector2 distanceOval = townArea.Center.ToVector2() - new Vector2(j, k);
								distanceOval.Y *= townArea.Width / (float)townArea.Height;
								if (distanceOval.Length() < 350)
								{
									return new Vector2D(startX, startY);
								}
							}
							Tile tile = SafeGetTile(j, k);
							if (ChestSafe(j, k))
							{
								if (tile.TileType == type)
								{
									tile.active(active: false);
									if (wet)
									{
										tile.liquid = byte.MaxValue;
									}
									if (wallType != -1)
									{
										tile.WallType = (ushort)wallType;
									}
								}
								else
								{
									return new Vector2D(startX, startY);
								}
							}
							Tile tileSafe = SafeGetTile((int)(j + (xVel + xDir) * 3), (int)(k + (yVel + yDir) * 3));
							if (tile.TileType != type)
							{
								return new Vector2D(startX, startY);
							}
							if (embedTownDepth > 10)
							{
								return new Vector2D(startX, startY);
							}
						}
						if (!(j >= 20 && j < Main.maxTilesX - 20 && k >= 20 && k < Main.maxTilesY - 20))
						{
							return new Vector2D(startX, startY);
						}
					}
				}

				checkSize += GenRand.Next(-50, 51) * 0.03;
				if (checkSize < size * 0.6)
				{
					checkSize = size * 0.6;
				}

				if (checkSize > size * 2)
				{
					checkSize = size * 2;
				}

				xVel += GenRand.Next(-20, 21) * 0.01;
				yVel += GenRand.Next(-20, 21) * 0.01;
				if (xVel < -1.0)
				{
					xVel = -1.0;
				}

				if (xVel > 1.0)
				{
					xVel = 1.0;
				}

				if (yVel < -1.0)
				{
					yVel = -1.0;
				}

				if (yVel > 1.0)
				{
					yVel = 1.0;
				}

				startX += (xDir + xVel) * 0.6;
				startY += (yDir + yVel) * 0.6;
			}
		}
		catch
		{
		}

		return new Vector2D(startX, startY);
	}

	private static float GetMineRoofOffset(int localX)
	{
		return MineRoofHeight - MathF.Pow(1 - localX / (float)MineRoofWidth, 0.4f) * MineRoofHeight;
	}

	/// <summary>
	/// 下天穹镇
	/// </summary>
	public static void BuildMainTown()
	{
		// 圆壳罩住天穹镇
		Point topLeft = new Point(MineRoofStartX, Main.maxTilesY - MineRoofBottomOffset);
		int length = MineRoofWidth;
		int height = MineRoofHeight;
		int x0CoordPerlin = GenRand.Next(1024);
		int y0CoordPerlin = GenRand.Next(1024);
		for (int i = 0; i < length; i++)
		{
			float roofOffset = GetMineRoofOffset(i);
			for (int j = 0; j < height; j++)
			{
				Point pos = new Point(i, j) + topLeft;
				Tile tile = SafeGetTile(pos);
				float noiseValueUp = GetLargeSmokeTexturePixelG(i + x0CoordPerlin, j + y0CoordPerlin) * 0.5f;

				if (ChestSafeArea(pos.X, pos.Y, 0, 0))
				{
					if (j > roofOffset + noiseValueUp * 15)
					{
						tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
						tile.HasTile = true;
					}
					if (j > roofOffset + noiseValueUp * 15 + 3)
					{
						tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
					}
				}
			}
		}
		length = 400;
		height = 400;
		for (int i = 0; i < length; i++)
		{
			float value = i / (float)length;
			value = height - MathF.Pow(value, 1.8f) * height;
			for (int j = 0; j < height; j++)
			{
				Point pos = new Point(i, j) + topLeft;
				Tile tile = SafeGetTile(pos);
				float noiseValue = GetLargeSmokeTexturePixelG(i + x0CoordPerlin, j + y0CoordPerlin) * 0.5f;
				if (j >= height - value + noiseValue * 25 && ChestSafeArea(pos.X, pos.Y, 0, 0))
				{
					tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
					tile.HasTile = true;
				}
				if (j >= height - value + noiseValue * 25 + 3)
				{
					tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
				}
			}
		}
		QuickBuild(YggdrasilTownTopLeft.X, YggdrasilTownTopLeft.Y, ModAsset.YggdrasilTown_01_517x274_Path);
		QuickBuild(YggdrasilTownTopLeft.X + 517, YggdrasilTownTopLeft.Y + 57, ModAsset.YggdrasilTown_02_189x218_Path);

		// Railway
		for (int t = 0; t <= 120; t++)
		{
			int dx = t * 3;
			int x = YggdrasilTownTopLeft.X + 706 + dx;
			int y = YggdrasilTownTopLeft.Y + 189;
			if (t == 120)
			{
				y -= 43;
				QuickBuild(x, y, ModAsset.OriginalPylonStation230x58_Path);
				break;
			}
			var checkPos = new Point(x + 2, y + 16);
			var checkTile = SafeGetTile(checkPos);
			if (checkTile.HasTile)
			{
				if (t % 15 == 14)
				{
					QuickBuild(x, y, ModAsset.MetroTunnelPiece_WithLamp3x16_Path);
				}
				else
				{
					QuickBuild(x, y, ModAsset.MetroTunnelPiece3x16_Path);
				}
			}
			else
			{
				if (t % 9 == 4)
				{
					QuickBuild(x, y, ModAsset.MetroBridgePiece_withPier3x15_Path);
					for (int dy = 0; dy < 300; dy++)
					{
						var tile = SafeGetTile(x + 1, y + dy + 15);
						if (tile.WallType > WallID.None)
						{
							break;
						}
						else
						{
							ChangeWall(tile, ModContent.WallType<IronTrackScaffolding>(), (int)TileChangeState.Forceful);
						}
					}
				}
				else
				{
					QuickBuild(x, y, ModAsset.MetroBridgePiece3x15_Path);
				}
			}
		}
	}

	public static void BuildMainTown_AccessoryStructure()
	{
		QuickBuild(YggdrasilTownTopLeft.X + 21, YggdrasilTownTopLeft.Y + 153, ModAsset.ElevatorEntrance_27x10_Path);
		int height = 0;
		BuildTheElevatorToMineAndSurface(YggdrasilTownTopLeft + new Point(20, 162), out height);
		var elevatorTop = new Point(YggdrasilTownTopLeft.X + 12, YggdrasilTownTopLeft.Y + 153 - height - 9);
		BuildMapIO(elevatorTop.X, elevatorTop.Y, ModAsset.TownElevatorTop_12x11_Path, true);
		for (int y = 2; y < 1000; y++)
		{
			var tile = SafeGetTile(elevatorTop + new Point(2, y));
			if (tile.WallType == WallID.None || tile.WallType == ModContent.WallType<LampWood_Wood_Wall>())
			{
				tile.WallType = (ushort)ModContent.WallType<LampWood_Wood_Wall>();
			}
			else
			{
				break;
			}
		}
		for (int y = 2; y < 1000; y++)
		{
			var tile = SafeGetTile(elevatorTop + new Point(9, y));
			if (tile.WallType == WallID.None || tile.WallType == ModContent.WallType<LampWood_Wood_Wall>())
			{
				tile.WallType = (ushort)ModContent.WallType<LampWood_Wood_Wall>();
			}
			else
			{
				break;
			}
		}
	}

	public static void BuildTheElevatorToMineAndSurface(Point pos, out int height)
	{
		height = 0;
		bool terminate = false;
		int emptyList = 0;
		for (int y = 0; y < 1000; y++)
		{
			bool emptyRow = true;
			for (int x = 0; x < 6; x++)
			{
				var tile = SafeGetTile(pos - new Point(x, y));
				if (tile.HasTile)
				{
					emptyRow = false;
					if (TileLoader.GetTile(tile.TileType) is CyanVineOreLarge or CyanVineOreLargeUp or CyanVineOreMiddle or CyanVineOreSmall or CyanVineOreSmallUp)
					{
						bool fail = false;
						bool effectOnly = false;
						bool noItem = true;
						TileLoader.GetTile(tile.TileType).KillTile(pos.X - x, pos.Y - y, ref fail, ref effectOnly, ref noItem);
					}
				}
			}
			if (emptyRow)
			{
				if (pos.Y - y <= 20260)
				{
					emptyList++;
				}
				if (emptyList >= 28)
				{
					terminate = true;
					y -= 28;
				}
			}
			else
			{
				emptyList = 0;
			}
			if (terminate)
			{
				PlaceRectangleAreaOfBlock(pos.X - 6, pos.Y - y, pos.X + 1, pos.Y, ModContent.TileType<StoneScaleWood>(), 0);
				PlaceRectangleAreaOfBlock(pos.X - 5, pos.Y - y, pos.X, pos.Y, -1, 0);
				PlaceRectangleAreaOfBlock(pos.X + 1, pos.Y - 8, pos.X + 1, pos.Y - 1, -1, 0);
				PlaceRectangleAreaOfWall(pos.X - 6, pos.Y - y, pos.X + 1, pos.Y + 2, ModContent.WallType<StoneDragonScaleWoodWall>(), 0);
				for (int y2 = 12; y2 < y - 12; y2 += 24)
				{
					var tile0 = SafeGetTile(pos.X - 3, pos.Y - y + y2);
					var tile1 = SafeGetTile(pos.X - 3, pos.Y - y + y2 + 1);
					if (!tile0.HasTile && !tile1.HasTile && tile0.WallType == ModContent.WallType<StoneDragonScaleWoodWall>() && tile1.WallType == ModContent.WallType<StoneDragonScaleWoodWall>())
					{
						PlaceFrameImportantTiles(pos.X - 3, pos.Y - y + y2, 1, 2, ModContent.TileType<YggdrasilTownElevatorTunnelLamp>());
					}
				}
				height = y;
				break;
			}
		}
	}

	/// <summary>
	/// 球冻温床
	/// </summary>
	public static void BuildJellyBallHotbed()
	{
		int upBound = Main.maxTilesY - 500;
		int bottomBound = Main.maxTilesY - 40;
		int leftBound = Main.maxTilesX - 350;
		int rightBound = Main.maxTilesX;
		Vector2 center = new Vector2((leftBound + rightBound) / 2f, (upBound + bottomBound) / 2f - 120f);
		float a = 150;
		float b = 83;
		for (int x = leftBound; x <= rightBound; x++)
		{
			for (int y = upBound; y <= bottomBound; y++)
			{
				Tile tile = SafeGetTile(x, y);
				Vector2 toCenter = center - new Vector2(x, y);
				float r = a - b * MathF.Sin(toCenter.ToRotation());
				toCenter.Y /= 1.2f;
				float valueNoise = GetLargeSmokeTexturePixelG((int)((toCenter.ToRotation() + MathHelper.TwoPi + 0.5f) * 400), (int)(toCenter.Length() * 0.7f));
				float valueNoiseSecretion = GetLargeSmokeTexturePixelB((int)((toCenter.ToRotation() + MathHelper.TwoPi + 0.5f) * 400), (int)(toCenter.Length() * 0.6f));
				float clearRange = 90f;
				float boundThick = 60f;
				if (toCenter.Length() > r)
				{
					valueNoise += 1;
					valueNoiseSecretion += 1;
				}
				else if (toCenter.Length() > r - boundThick)
				{
					valueNoise += 1 + (toCenter.Length() - r) / boundThick;
					valueNoiseSecretion += 1 + (toCenter.Length() - r) / boundThick;
				}
				else if (toCenter.Length() < clearRange)
				{
					valueNoise -= (clearRange - toCenter.Length()) / clearRange;
					valueNoiseSecretion -= (clearRange - toCenter.Length()) / clearRange;
				}
				if (valueNoise < 0.6f)
				{
					tile.HasTile = false;
				}
				else if (valueNoise <= 1)
				{
					tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
					tile.HasTile = true;
				}
				if (valueNoiseSecretion >= 0.5f && !tile.HasTile && valueNoise <= 1)
				{
					tile.TileType = (ushort)ModContent.TileType<JellyBallSecretion>();
					tile.HasTile = true;
				}
				float valueNoise2 = GetLargeSmokeTexturePixelG(x, y);
				if (y < upBound + 30)
				{
					valueNoise2 += (upBound + 30 - y) / 30f;
				}
				if (toCenter.Y > -120)
				{
					if (valueNoise > 1 && x > center.X)
					{
						if (valueNoise2 < 0.5f)
						{
							if (!tile.HasTile)
							{
								tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
								tile.HasTile = true;
							}
						}
					}
				}
			}
		}

		for (int h = 0; h < 60; h++)
		{
			Vector2 pos = center + new Vector2(-h * 4f, 0);
			PlaceCircleAreaOfBlockWithRandomNoise(pos, MathF.Pow(8, 1 + h / 120f), -1);
		}

		for (int x = leftBound; x <= rightBound; x++)
		{
			for (int y = upBound; y <= bottomBound; y++)
			{
				Vector2 toCenter = center - new Vector2(x, y);
				toCenter.Y /= 1.2f;
				float r = a - b * MathF.Sin(toCenter.ToRotation());
				if (toCenter.Length() <= r)
				{
					if (GenRand.NextBool(22))
					{
						CrawlCarpetOfTile(x, y, GenRand.Next(20, 70), 5, ModContent.TileType<JellyBallSecretion>(), GenRand.NextBool());
					}
				}
			}
		}

		// SmoothTile_XXYY(leftBound, upBound, rightBound, bottomBound);
		string mapIOPath = ModAsset.HotbedObervatory_66x44_Path;
		QuickBuild(rightBound - 100, (int)center.Y, mapIOPath);

		for (int x = leftBound; x <= rightBound; x++)
		{
			for (int y = upBound; y <= bottomBound; y++)
			{
				Tile tile = SafeGetTile(x, y);
				Vector2 toCenter = center - new Vector2(x, y);
				float r = a - b * MathF.Sin(toCenter.ToRotation());
				toCenter.Y /= 1.2f;
				float valueNoise = GetLargeSmokeTexturePixelG((int)((toCenter.ToRotation() + MathHelper.TwoPi + 0.5f) * 400), (int)(toCenter.Length() * 0.7f));
				float valueNoiseWall = CellPixel[(int)((toCenter.ToRotation() + MathHelper.TwoPi + 0.5f) * 400) % 512, (int)(toCenter.Length() * 0.7f) % 512] / 255f;
				float valueNoiseWallWood = GetLargeSmokeTexturePixelR((int)((toCenter.ToRotation() + MathHelper.TwoPi + 0.5f) * 400), (int)(toCenter.Length() * 0.7f));
				float clearRange = 90f;
				float boundThick = 60f;
				if (toCenter.Length() > r)
				{
					valueNoise += 1;
				}
				else if (toCenter.Length() > r - boundThick)
				{
					valueNoise += 1 + (toCenter.Length() - r) / boundThick;
				}
				else if (toCenter.Length() < clearRange)
				{
					valueNoise -= (clearRange - toCenter.Length()) / clearRange;
				}
				if (valueNoiseWall < 0.5f)
				{
					if (valueNoise <= 1 && (tile.WallType == (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>() || tile.WallType == (ushort)ModContent.WallType<JellyBallSecretionWall>() || tile.WallType == (ushort)ModContent.WallType<DarkForestSoilWall_Unsafe>()))
					{
						tile.WallType = WallID.None;
					}
				}
				else if (valueNoise <= 1)
				{
					tile.WallType = (ushort)ModContent.WallType<JellyBallSecretionWall>();
				}
				if (valueNoiseWallWood >= 0.5f && valueNoise <= 1)
				{
					tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
				}
				float valueNoise2 = GetLargeSmokeTexturePixelG(x, y);
				if (y < upBound + 30)
				{
					valueNoise2 += (upBound + 30 - y) / 30f;
				}
				if (toCenter.Y > -120)
				{
					if (valueNoise > 1 && x > center.X)
					{
						if (valueNoise2 < 0.45f)
						{
							if (tile.WallType == WallID.None)
							{
								tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
							}
						}
					}
				}
			}
		}

		ExtendJellyBallHotbed();
		ScatterStoneBridgePots(
			leftBound,
			rightBound - 5,
			upBound,
			bottomBound,
			48,
			tile => tile.TileType == ModContent.TileType<StoneScaleWood>() || tile.TileType == ModContent.TileType<JellyBallSecretion>());
	}

	/// <summary>
	/// 生成灯木森林和暮光森林
	/// </summary>
	private static void BuildForests()
	{
		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.LampWoodMesa");

		// 生成灯木平台和生命灯木
		var lampWoodPlatforms = BuildLampWoodTerrain();

		Main.statusText = Language.GetTextValue("Mods.Everglow.WorldGen.YggdrasilTown.TwilightForest");
		int top = DomeBottom;
		int bottom = Main.maxTilesY - 760;

		// 生成暮光草地并记录小屋候选位置
		var roomCandidates = BuildTwilightGrassland(top, bottom);

		// 生成暮光球泡地形，先挖空再建房
		BuildTwilightBubbleTerrain(top, bottom);

		// 生成球泡内的遗迹和暮光树
		BuildTwilightBubbleRooms();

		// 生成灯木平台上的房屋和罐子
		BuildLampWoodRooms(lampWoodPlatforms);

		// 生成暮光草地上的小屋
		foreach (var candidate in roomCandidates)
		{
			BuildTwilightCellRoom(candidate);
		}

		// 生成暮光草地上的罐子
		ScatterStoneBridgePots(
			20,
			Main.maxTilesX - 20,
			top - 400,
			bottom + 260,
			72,
			tile => tile.TileType == ModContent.TileType<TwilightGrassBlock>());

		// 将遗迹钥匙分配到宝箱中
		PlaceTwilightCastleKeys(top, bottom);
	}

	private static List<(int Left, int Right, int Y)> BuildLampWoodTerrain()
	{
		var platforms = new List<(int Left, int Right, int Y)>();
		int upBound = Main.maxTilesY - 1660;
		int bottomBound = Main.maxTilesY - 480;
		for (int i = 0; i < 1000; i++)
		{
			int x0CoordPerlin = GenRand.Next(1024);
			int y0CoordPerlin = GenRand.Next(1024);

			// 随机取点
			int checkX = GenRand.Next(50, Main.maxTilesX - 49);
			int checkY = GenRand.Next(upBound, bottomBound);

			// 如果上下左右都有大于100的空间且不在中心遗迹区
			if (CheckSpaceWidth(checkX, checkY) > 100 && CheckSpaceDown(checkX, checkY) > 100 && CheckSpaceUp(checkX, checkY) > 100 && (new Vector2(checkX, checkY) - TwilightRelicCenter).Length() > 400 && checkX < Main.maxTilesX - 200 && checkY < Main.maxTilesY - 620)
			{
				int startX = Math.Max(0, checkX - CheckSpaceLeft(checkX, checkY) - 60);
				int endX = Math.Min(checkX + CheckSpaceRight(checkX, checkY) + 60, Main.maxTilesX);
				platforms.Add((startX, endX, checkY));

				// 大致铺设一遍地形
				for (int x = startX; x <= endX; x++)
				{
					for (int y = checkY - 30; y <= checkY + 30; y++)
					{
						Tile tile = SafeGetTile(x, y);
						float addXValue = 0;
						float addYValue = GetLargeSmokeTexturePixelG(x + x0CoordPerlin, y + y0CoordPerlin) * 0.5f;
						if (tile.WallType == ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>())
						{
							addXValue = EmbeddingDepthOfTileType(x, y, ModContent.TileType<StoneScaleWood>(), 10) / 20f;
						}
						float value = addYValue + Math.Abs(checkY - y) / 30f + addXValue;
						int type = ModContent.TileType<DarkForestSoil>();
						if (value > 0.9)
						{
							type = ModContent.TileType<DarkForestGrass>();
						}
						if (value > 1)
						{
							continue;
						}
						tile.TileType = (ushort)type;
						tile.HasTile = true;
						if (value < 0.94)
						{
							tile.WallType = (ushort)ModContent.WallType<DarkForestSoilWall_Unsafe>();
						}
					}
				}

				// 精细铺设边角
				for (int x = startX - 10; x <= endX + 10; x++)
				{
					for (int y = checkY - 40; y <= checkY + 40; y++)
					{
						int depth = EmbeddingDepthOfTileType(x, y, ModContent.TileType<DarkForestGrass>());
						if (depth <= 4 && depth > 0)
						{
							if (TerrianSurfaceDiscontinuity(x, y, 4) > 0.30f)
							{
								for (int t = -7; t <= 7; t++)
								{
									Vector2 pos = new Vector2(x, y);
									Vector2 vel = TerrianSurfaceNormal(x, y, 4, ModContent.TileType<FemaleLampWood>()).RotatedBy(t / 10f);
									for (int u = 0; u < 5; u++)
									{
										pos += vel;
										Tile tile = SafeGetTile((int)pos.X, (int)pos.Y);
										tile.TileType = (ushort)ModContent.TileType<FemaleLampWood>();
										tile.HasTile = true;
									}
								}
							}
						}
					}
				}

				// 铺设物替换为草
				for (int x = startX - 20; x <= endX + 20; x++)
				{
					for (int y = checkY - 50; y <= checkY + 50; y++)
					{
						Tile tile = SafeGetTile(x, y);
						if (tile.TileType == (ushort)ModContent.TileType<FemaleLampWood>())
						{
							tile.TileType = (ushort)ModContent.TileType<DarkForestGrass>();
							tile.HasTile = true;
						}
					}
				}

				// 点缀岩石
				for (int x = startX - 10; x <= endX + 10; x++)
				{
					for (int y = checkY - 40; y <= checkY + 40; y++)
					{
						float aValue = GetLargeSmokeTexturePixelR(x + x0CoordPerlin, y + y0CoordPerlin) * 0.5f;
						float bValue = Math.Abs(checkY - y) / 120f - 0.1f + Math.Max(0, Math.Abs(checkX - x) / 120f - 0.6f);
						if (aValue + bValue < 0.2f)
						{
							Tile tile = SafeGetTile(x, y);
							tile.TileType = (ushort)ModContent.TileType<YggdrasilGrayRock>();
							tile.HasTile = true;
						}
					}
				}

				// 生命灯木
				if (platforms.Count > 12)
				{
					Vector2 checkTrunk = new Vector2(Main.maxTilesX - 100, Main.maxTilesY - 560);

					// Lamp wood mesa
					// 低于某个点位则填满泥土
					int radiusI = 240;
					Vector2 mesaOffset = new Vector2(0, -60);
					for (int x0 = -radiusI; x0 <= radiusI; x0++)
					{
						for (int y0 = -radiusI; y0 <= radiusI; y0++)
						{
							Tile tile = SafeGetTile(checkTrunk + mesaOffset + new Vector2(x0, y0));
							float aValue = GetLargeSmokeTexturePixelR(x0 + x0CoordPerlin, y0 + y0CoordPerlin);
							if (new Vector2(x0, y0).Length() <= radiusI - aValue * 10)
							{
								if (y0 > radiusI * 0.4f + aValue * 5)
								{
									tile.TileType = (ushort)ModContent.TileType<DarkForestGrass>();
									tile.HasTile = true;
								}
								if (y0 > radiusI * 0.41f + aValue * 5)
								{
									tile.TileType = (ushort)ModContent.TileType<DarkForestSoil>();
									tile.HasTile = true;
									tile.WallType = (ushort)ModContent.WallType<DarkForestSoilWall_Unsafe>();
								}
							}
						}
					}

					List<(Vector2 TrunkPos, float Width)> trunkPoints = new List<(Vector2, float)>();
					checkTrunk = new Vector2(Main.maxTilesX - 100, Main.maxTilesY - 500);
					LifeLampTreeStructure(trunkPoints, checkTrunk, new Vector2(0, -10), 50, 12);
					for (int t = 0; t < trunkPoints.Count; t++)
					{
						Vector2 trunkPoint = trunkPoints[t].TrunkPos;
						float jointWidth = trunkPoints[t].Width;
						CircleTile(trunkPoint, jointWidth, ModContent.TileType<FemaleLampWood>());
						CircleWall(trunkPoint, Math.Max(jointWidth - 1, 0), ModContent.WallType<FemaleLampWoodWall_Unsafe>());
					}
					for (int t = 0; t < trunkPoints.Count; t++)
					{
						Vector2 trunkPoint = trunkPoints[t].TrunkPos;
						float jointWidth = trunkPoints[t].Width;
						CircleTile(trunkPoint, Math.Max(jointWidth - 3, 0), -1, true);
					}
					for (int t = 5; t < trunkPoints.Count; t++)
					{
						Vector2 trunkPoint = trunkPoints[t].TrunkPos;
						float jointWidth = trunkPoints[t].Width + Main.rand.NextFloat(3) - 2;
						Vector2 placePos = trunkPoint + new Vector2(jointWidth * (GenRand.NextBool(2) ? -1 : 1), 0).RotatedByRandom(MathHelper.TwoPi);
						float distanceToLeaves = To100NearestTileTypeBlockDistance((int)placePos.X, (int)placePos.Y, ModContent.TileType<FemaleLampLeaves>());
						float distanceToWood = To100NearestTileTypeBlockDistance((int)placePos.X, (int)placePos.Y, ModContent.TileType<FemaleLampWood>());
						if (distanceToLeaves > 7 && jointWidth > 2 && distanceToWood <= 2)
						{
							Tile tile = SafeGetTile(placePos);
							if (tile.WallType != ModContent.WallType<FemaleLampWoodWall_Unsafe>())
							{
								tile.TileType = (ushort)ModContent.TileType<FemaleLampLeaves>();
								tile.HasTile = true;
							}
						}
					}
					break;
				}
			}
		}
		return platforms;
	}

	private static (int Width, int Height) ReadForestRoomSize(string path)
	{
		var map = new MapIO(0, 0);
		// ReadWidth 读取模板头时会同时设置宽高。
		map.ReadWidth(ModIns.Mod.GetFileStream(path));
		return (map.width, map.height);
	}

	private static void BuildLampWoodRooms(List<(int Left, int Right, int Y)> platforms)
	{
		var roomPositions = new List<Vector2>();
		foreach (var (startX, endX, checkY) in platforms)
		{
			int minX = startX + 40;
			int maxX = endX - 40;
			if (minX > maxX)
			{
				(minX, maxX) = (maxX, minX);
			}

			bool built = false;
			for (int attempt = 0; attempt < 100 && !built; attempt++)
			{
				int x = GenRand.Next(minX, maxX);
				for (int y = checkY - 25; y > checkY - 30; y--)
				{
					string mapIOPath = Main.rand.Next(8) switch
					{
						0 => ModAsset.LampWood_Legacy_1_17x13_Path,
						1 => ModAsset.LampWood_Legacy_2_22x14_Path,
						2 => ModAsset.LampWood_Legacy_3_18x14_Path,
						3 => ModAsset.LampWood_Legacy_4_26x22_Path,
						4 => ModAsset.LampWood_Legacy_5_17x8_Path,
						5 => ModAsset.LampWood_Legacy_6_16x11_Path,
						6 => ModAsset.LampWood_Legacy_7_23x15_Path,
						_ => ModAsset.LampWood_Legacy_8_16x16_Path,
					};
					var (roomWidth, roomHeight) = ReadForestRoomSize(mapIOPath);
					if (x < 50 || x + roomWidth > Main.maxTilesX - 50)
					{
						continue;
					}
					int floorY = y;
					while (floorY < y + 50 && !CanPlaceLampWoodRoom(x, floorY, roomWidth, roomHeight))
					{
						floorY++;
					}
					var position = new Vector2(x, floorY);
					if (floorY == y + 50 || roomPositions.Any(point => Vector2.Distance(point, position) < 100))
					{
						continue;
					}

					built = true;
					roomPositions.Add(position);
					QuickBuild(x, floorY - roomHeight, mapIOPath);
					FillLampWoodChestXYWH(x, floorY - roomHeight, roomWidth, roomHeight);
					for (int xi = x; xi < x + roomWidth; xi++)
					{
						for (int yi = floorY; yi < floorY + LampWoodFoundationDepth; yi++)
						{
							Tile tileBottomGrass = SafeGetTile(xi, yi);
							tileBottomGrass.TileType = (ushort)ModContent.TileType<DarkForestGrass>();
							tileBottomGrass.HasTile = true;
						}
					}
				}
			}

			// 罐子
			for (int x = startX; x <= endX; x++)
			{
				for (int y = checkY - 40; y <= checkY + 10; y++)
				{
					float valueG = GetLargeSmokeTexturePixelG(x * 2.24f, y * 2.24f);
					Tile tile0 = SafeGetTile(x, y);
					Tile tile1 = SafeGetTile(x + 1, y);
					Tile tile2 = SafeGetTile(x, y + 1);
					Tile tile3 = SafeGetTile(x + 1, y + 1);
					Tile tile4 = SafeGetTile(x, y - 1);
					Tile tile5 = SafeGetTile(x + 1, y - 1);

					// 罐子
					if (valueG > 0.4f)
					{
						if (!tile0.HasTile && !tile1.HasTile && !tile4.HasTile && !tile5.HasTile && tile2.HasTile && tile3.HasTile && tile2.Slope == SlopeType.Solid && (tile2.TileType == ModContent.TileType<DarkForestGrass>() || tile2.TileType == ModContent.TileType<DarkForestSoil>()) && tile3.Slope == SlopeType.Solid && (tile3.TileType == ModContent.TileType<DarkForestGrass>() || tile3.TileType == ModContent.TileType<DarkForestSoil>()))
						{
							if (GenRand.NextBool(3))
							{
								if (GenRand.NextBool(2))
								{
									PlaceFrameImportantTiles(x, y - 1, 2, 2, ModContent.TileType<LampWoodPot>(), GenRand.Next(6) * 36);
								}
								else
								{
									PlaceFrameImportantTiles(x, y - 1, 2, 2, TileID.Pots, GenRand.Next(3) * 36, 36);
								}
							}
						}
					}
				}
			}
		}
	}

	/// <summary>
	/// 逐列查找最近的地表，取高度中位数，避免单个高点抬起整间房
	/// </summary>
	private static int FindForestFloor(int x, int y, int width, int searchRange)
	{
		Span<int> heights = stackalloc int[width];
		int count = 0;
		for (int column = x; column < x + width; column++)
		{
			for (int dy = 0; dy <= searchRange; dy++)
			{
				if (IsSurface(column, y + dy))
				{
					heights[count++] = y + dy;
					break;
				}
				if (dy > 0 && IsSurface(column, y - dy))
				{
					heights[count++] = y - dy;
					break;
				}
			}
		}
		if (count * 2 < width)
		{
			return -1;
		}
		heights[..count].Sort();
		return heights[count / 2];

		static bool IsSurface(int column, int row)
		{
			var tile = SafeGetTile(column, row);
			return tile.HasTile && Main.tileSolid[tile.TileType] && !Main.tileFrameImportant[tile.TileType]
				&& !SafeGetTile(column, row - 1).HasTile;
		}
	}

	private static bool OverlapsTwilightBubble(int x, int y, int width, int height)
	{
		foreach (var bubble in TwilightBubbles)
		{
			float dx = bubble.Center.X - Math.Clamp(bubble.Center.X, x, x + width - 1);
			float dy = bubble.Center.Y - Math.Clamp(bubble.Center.Y, y, y + height - 1);
			if (dx * dx + dy * dy <= bubble.Radius * bubble.Radius)
			{
				return true;
			}
		}
		return false;
	}

	private static bool CanPlaceLampWoodRoom(int x, int floorY, int width, int height)
	{
		// QuickBuild 从左上角放置模板，安全检查还要覆盖下方的地基。
		return CanSupport(x) && CanSupport(x + width - 1)
			&& !OverlapsTwilightBubble(x, floorY - height, width, height + LampWoodFoundationDepth)
			&& ChestSafeArea(x, floorY - height, width - 1, height + LampWoodFoundationDepth - 1);

		bool CanSupport(int column)
		{
			var floor = SafeGetTile(column, floorY);
			return !SafeGetTile(column, floorY - height).HasTile && floor.HasTile
				&& (floor.TileType == ModContent.TileType<DarkForestGrass>() || floor.TileType == ModContent.TileType<DarkForestSoil>());
		}
	}

	/// <summary>
	/// Fill all lampwood chest by given area if exist.
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <param name="width"></param>
	/// <param name="height"></param>
	public static void FillLampWoodChestXYWH(int x, int y, int width, int height)
	{
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				WorldGenMisc.TryFillChest(x + i, y + j, LampWoodChestContents());
			}
		}
	}

	/// <summary>
	/// Fill all twilight chest by given area if exist.
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <param name="width"></param>
	/// <param name="height"></param>
	public static void FillTwilightChestXYWH(int x, int y, int width, int height)
	{
		for (int i = 0; i < width; i++)
		{
			for (int j = 0; j < height; j++)
			{
				WorldGenMisc.TryFillChest(x + i, y + j, TwilightNormalChestContents());
			}
		}
	}

	/// <summary>
	/// 创建一个生命灯树
	/// </summary>
	/// <param name="trunkPoints"></param>
	/// <param name="startPoint"></param>
	/// <param name="maxStep"></param>
	/// <param name="width"></param>
	/// <param name="velocity">树干的初始生长向量；每步位移按当前宽度缩放，随后受随机偏移和回旋影响。</param>
	public static void LifeLampTreeStructure(List<(Vector2 TrunkPos, float Width)> trunkPoints, Vector2 startPoint, Vector2 velocity, float maxStep, float width)
	{
		Vector2 checkTrunk = startPoint;
		float maxWidth = width;
		float direction = GenRand.NextBool(2) ? -1 : 1;
		float omega = 0;
		for (int checkMax = 5; checkMax < 100; checkMax++)
		{
			Vector2 checkPoint = startPoint + velocity * width / 24f * checkMax;
			bool end = false;
			foreach (var point in trunkPoints)
			{
				if ((checkPoint - point.TrunkPos).Length() < width)
				{
					end = true;
					break;
				}
			}
			if (end)
			{
				if (maxStep > checkMax)
				{
					maxStep = checkMax;
				}
				break;
			}
		}
		for (int step = 0; step < maxStep; step++)
		{
			trunkPoints.Add((checkTrunk, width));
			checkTrunk += (velocity + velocity.RotatedBy(MathHelper.PiOver2) * GenRand.NextFloat(-0.2f, 0.2f)) * width / 24f;

			// 超过步数收缩
			if (step > maxStep * 0.6f)
			{
				width = maxWidth * (1 - MathF.Cos((maxStep - step) / (maxStep * 0.4f) * MathF.PI)) * 0.5f;
			}

			// 超过距离回旋
			if ((checkTrunk - startPoint).Length() > 10 * width)
			{
				if (MathF.Abs(omega) < 0.1f)
				{
					omega += direction * 0.01f;
				}
				maxWidth *= 0.995f;
			}
			velocity = velocity.RotatedBy(omega);
			width = Math.Min(width, maxWidth);
			if (width < 2)
			{
				break;
			}
			if (MathF.Abs(omega) >= 0.01f)
			{
				velocity *= 0.99f;
			}
			if (velocity.Length() < 5)
			{
				break;
			}
			if (step > maxStep * 0.2f)
			{
				if (!GenRand.NextBool(3) && trunkPoints.Count < 3000 && width > 5)
				{
					Vector2 newVel = velocity.RotatedBy(GenRand.NextFloat(0.8f, 1.3f) * (GenRand.NextBool(2) ? -1 : 1));
					LifeLampTreeStructure(trunkPoints, checkTrunk + newVel * 0.2f, newVel, (maxStep - step) * GenRand.NextFloat(0.6f, 3.7f), width * GenRand.NextFloat(0.35f, 0.55f));
				}
			}
		}
	}

	/// <summary>
	/// 挑战者石牢
	/// </summary>
	private static void BuildStoneCageOfChallenges()
	{
		int buildX = Main.maxTilesX / 2 - 300;
		int buildY = Main.maxTilesY - 1960;
		int x0CoordPerlin = GenRand.Next(1024);
		int y0CoordPerlin = GenRand.Next(1024);

		// 清扫周围物块腾出空间
		for (int x = 0; x < 450; x += 30)
		{
			CircleTileWithRandomNoise(new Vector2(buildX + x, buildY), 90, -1, 20, true);
		}
		CircleTileWithRandomNoise(new Vector2(buildX + 480, buildY), 90, ModContent.TileType<StoneScaleWood>(), 30, true);

		// 第一层与第二层交界处的穹顶
		Point domeNoise = GetDomeNoiseOffset();
		for (int x = 0; x <= Main.maxTilesX - 1; x += 1)
		{
			for (int y = TownTop; y <= DomeBottom; y += 1)
			{
				float density = DomeDensity(x, y, domeNoise);
				if (density < 0.8f)
				{
					Tile tile = SafeGetTile(x, y);
					tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
					if (density < 0.75f)
					{
						tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
					}
					tile.HasTile = true;
				}
			}
		}

		// 电梯间
		// QuickBuild(buildX, buildY, ModAsset.LiftRoomOfChallengerHall40x22_Path);
		int step2X = buildX + 40;
		int step2Y = buildY + 3;
		PlaceRectangleAreaOfBlock(step2X, step2Y, step2X + 480, step2Y + 9, ModContent.TileType<StoneScaleWood>());
		KillRectangleAreaOfTile(step2X, step2Y + 2, step2X + 480, step2Y + 7);

		// 上半部分石壁
		for (int x = step2X; x <= step2X + 480; x += 1)
		{
			for (int y = TownTop; y <= step2Y; y += 1)
			{
				float aValue = GetLargeSmokeTexturePixelR(Math.Abs(x * 4.3f + x0CoordPerlin), Math.Abs(y * 4.3f + y0CoordPerlin));
				float bValue = MathF.Abs((y - step2Y) / 100f);
				float cValue = (x - step2X + 20) / 50f;
				cValue *= cValue;
				cValue = MathF.Pow(cValue, 0.9f);
				if (aValue + bValue < cValue)
				{
					Tile tile = SafeGetTile(x, y);
					tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
					tile.HasTile = true;
				}
			}
		}

		// 上半部分挖空
		for (int x = step2X; x <= step2X + 480; x += 1)
		{
			for (int y = TownTop; y <= step2Y + 1; y += 1)
			{
				float aValue = GetLargeSmokeTexturePixelR(Math.Abs(x * 4.3f + x0CoordPerlin), Math.Abs(y * 4.3f + y0CoordPerlin));
				float bValue = MathF.Abs((y - step2Y) / 70f);
				float cValue = (x - step2X - 240) / 200f;
				cValue *= cValue;
				cValue = 1 - cValue;
				cValue = MathF.Pow(cValue, 0.9f);
				if (aValue * 0.3f + bValue < cValue)
				{
					Tile tile = SafeGetTile(x, y);
					tile.HasTile = false;
				}
			}
		}

		// 琥珀洞穴
		int caveY = TownTop - 60;
		Point amberCaveCenter = new Point(step2X + 240, (int)(caveY + (step2Y - caveY) * 0.3f));
		for (int x = step2X; x <= step2X + 480; x += 1)
		{
			for (int y = caveY; y <= step2Y + 1; y += 1)
			{
				float aValue = 1 - GetCellPixel(Math.Abs(x * 4.3f + x0CoordPerlin), Math.Abs(y * 8.6f + y0CoordPerlin));
				Vector2 distance = new Vector2(x, y) - amberCaveCenter.ToVector2();
				distance.Y *= 3;
				float bValue = (100 - distance.Length()) / 100f;
				Tile tile = SafeGetTile(x, y);
				if (tile.HasTile)
				{
					float cValue = aValue + bValue;
					if (cValue > 0.4f)
					{
						tile.TileType = (ushort)ModContent.TileType<YggdrasilTown.Tiles.Eldamber>();
						tile.HasTile = true;
					}
					if (cValue > 0.6f)
					{
						tile.WallType = (ushort)ModContent.WallType<EldamberWall>();
					}
					if (cValue > 0.7f)
					{
						tile.HasTile = false;
					}
				}
			}
		}

		// 下半部分石壁
		for (int x = step2X; x <= step2X + 480; x += 1)
		{
			float progress = (x - step2X) / 480f;
			float edgeBlend = MathHelper.SmoothStep(0f, 1f, MathF.Min(progress, 1f - progress) * 8f);
			float broadNoise = (GetLargeSmokeTexturePixelG(x * 1.1f + x0CoordPerlin, y0CoordPerlin) - 0.5f) * 120f;
			float detailNoise = (GetLargeSmokeTexturePixelB(x * 4.3f + x0CoordPerlin, y0CoordPerlin) - 0.5f) * 32f;
			float thickness = MathF.Max(0f, MathF.Pow(progress, 1.4f) * 300f + (broadNoise + detailNoise) * edgeBlend);
			float edgeDepth = Math.Clamp(thickness * 0.2f, 1f, 30f);

			for (int y = step2Y + 7; y <= step2Y + 500; y += 1)
			{
				float bValue = GetLargeSmokeTexturePixelR(Math.Abs(x * 4.3f + x0CoordPerlin), Math.Abs(y * 4.3f + y0CoordPerlin));
				int thick = y - step2Y - 7;
				if (thick > thickness)
				{
					break;
				}
				// 让边缘随噪声逐渐变薄，避免沿厚度上限截出整齐的斜面。
				if (thick > thickness - edgeDepth)
				{
					bValue += (thick - thickness + edgeDepth) / edgeDepth;
				}
				Tile tile = SafeGetTile(x, y);
				if (tile.HasTile)
				{
					bValue += 1f;
				}
				if (tile.WallType > WallID.None)
				{
					bValue += 0.5f;
					if (x > step2X + 400)
					{
						bValue += (x - step2X - 400) / 80f;
					}
				}
				if (bValue < 1f)
				{
					bool shouldFill = true;
					foreach (var pos in TwilightBubbles)
					{
						if ((new Vector2(x, y) - pos.Center).Length() < 90)
						{
							shouldFill = false;
						}
					}
					if (shouldFill)
					{
						tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
						tile.HasTile = true;
					}
				}
			}
		}

		// 台阶
		for (int k = 0; k < 32; k++)
		{
			Point center = new Point(buildX + 35, step2Y + 8 + k * 16);
			if (k > 2)
			{
				center.X += Main.rand.Next(-8, 9);
			}
			if (k > 4)
			{
				center.X += Main.rand.Next(-16, 17);
			}
			if (k > 4 && (CheckSpaceLeft(center) < 10 || CheckSpaceRight(center) < 10))
			{
				break;
			}
			int width = Main.rand.Next(6, 8);
			Point pos0 = center + new Point(-width, 0);
			Point pos1 = center + new Point(-width + 2, -1);
			Point pos2 = center + new Point(width - 2, -1);

			Point pos3 = center + new Point(width, 0);
			Point pos4 = center + new Point(width - 2, 1);
			Point pos5 = center + new Point(-width + 2, 1);
			List<Point> stepTiles = GetPolygonAreaOfTilePos([pos0, pos1, pos2, pos3, pos4, pos5]);
			foreach (var pos in stepTiles)
			{
				var tile = SafeGetTile(pos);
				if (!tile.HasTile)
				{
					tile.TileType = (ushort)ModContent.TileType<YggdrasilTown.Tiles.StoneScaleWood>();
					tile.HasTile = true;
				}
			}
		}

		PlaceFrameImportantTiles(step2X + 236, step2Y - 3, 20, 10, ModContent.TileType<SquamousShellSeal>());
	}

	// 植被生成前，仅在分界区域完全空白时铺设隔水层，避免填埋通道和水下房间。
	private static void EnsureDomeRoof()
	{
		for (int y = Layer1To2BoundaryY; y < TownTop; y++)
		{
			for (int x = 0; x < Main.maxTilesX; x++)
			{
				var tile = Main.tile[x, y];
				if (tile.HasTile || tile.WallType != WallID.None || tile.LiquidAmount != 0)
				{
					return;
				}
			}
		}

		PlaceRectangleAreaOfBlock(0, Layer1To2BoundaryY, Main.maxTilesX - 1, TownTop - 1, ModContent.TileType<StoneScaleWood>());
		PlaceRectangleAreaOfWall(0, Layer1To2BoundaryY, Main.maxTilesX - 1, TownTop - 1, ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>());
	}

	private static List<Point> BuildTwilightGrassland(int top, int bottom)
	{
		var candidates = new List<Point>();
		for (int i = 0; i < 1000; i++)
		{
			int x = GenRand.Next(20, Main.maxTilesX - 19);
			int y = GenRand.Next(top, bottom);
			var position = new Vector2(x, y);
			if (Vector2.Distance(position, TwilightRelicCenter) <= 300)
			{
				continue;
			}

			CrawlCarpetOfTypeTile(x, y, GenRand.Next(150, 450), 12, ModContent.TileType<TwilightGrassBlock>(), ModContent.TileType<StoneScaleWood>());
			if (!candidates.Any(other => Vector2.Distance(other.ToVector2(), position) < 60))
			{
				candidates.Add(new Point(x, y));
			}
		}
		return candidates;
	}

	private static void PlaceTwilightCastleKeys(int top, int bottom)
	{
		// 暮光地层里、遗迹范围外的箱子中均匀抽出 10 个，各放一把遗迹钥匙。
		var twilightChests = new List<Chest>();
		foreach (Chest chest in Main.chest)
		{
			if (chest == null || chest.y < top - 30 || chest.y >= bottom)
			{
				continue;
			}
			if ((new Vector2(chest.x, chest.y) - TwilightRelicCenter).Length() <= 260f)
			{
				continue;
			}
			Tile tile = Main.tile[chest.x, chest.y];
			if (!tile.HasTile || !TileID.Sets.BasicChest[tile.TileType])
			{
				continue;
			}
			twilightChests.Add(chest);
		}
		if (twilightChests.Count < 10)
		{
			throw new InvalidOperationException($"Expected at least 10 twilight chests for castle keys, found {twilightChests.Count}.");
		}
		int keyType = ModContent.ItemType<TwilightCastleKey>();
		for (int i = 0; i < 10; i++)
		{
			int pick = GenRand.Next(i, twilightChests.Count);
			(twilightChests[i], twilightChests[pick]) = (twilightChests[pick], twilightChests[i]);
			int slot = Array.FindIndex(twilightChests[i].item, item => item == null || item.IsAir);
			if (slot < 0)
			{
				throw new InvalidOperationException("Twilight chest has no empty slot for a castle key.");
			}
			twilightChests[i].item[slot] = new Item(keyType);
		}
	}

	private static void BuildTwilightBubbleTerrain(int top, int bottom)
	{
		TwilightBubbles.Clear();

		for (int i = 0; i < 600; i++)
		{
			int x = GenRand.Next(20, Main.maxTilesX - 19);
			int y = GenRand.Next(top, bottom);
			int range = GenRand.Next(90, 200);
			if ((new Vector2(x, y) - LifeLampWoodRootPos).Length() > 300 + range && (new Vector2(x, y) - TwilightRelicCenter).Length() > 300 + range)
			{
				Vector2 basePos = new Vector2(x, y);
				bool canBuild = true;
				foreach (YggdrasilWorld.TwilightBubble v in TwilightBubbles)
				{
					// 空出中心并且与另外一个点保持距离
					if ((basePos - v.Center).Length() < 420)
					{
						canBuild = false;
						break;
					}
				}
				if (!canBuild)
				{
					continue;
				}
				TwilightBubbles.Add(new YggdrasilWorld.TwilightBubble(basePos, range));
				BuildTwilightLand_Shell(basePos, range);

				// 低于某个点位则填满泥土
				int x0CoordPerlin = GenRand.Next(1024);
				int y0CoordPerlin = GenRand.Next(1024);
				int radiusI = range - 15;
				for (int x0 = -radiusI; x0 <= radiusI; x0++)
				{
					for (int y0 = -radiusI; y0 <= radiusI; y0++)
					{
						Tile tile = SafeGetTile(basePos + new Vector2(x0, y0));
						Tile tileUp = SafeGetTile(basePos + new Vector2(x0, y0 - 1));
						float aValue = GetLargeSmokeTexturePixelR(x0 + x0CoordPerlin, y0 + y0CoordPerlin);
						if (new Vector2(x0, y0).Length() <= radiusI - aValue * 10)
						{
							if (!TileID.Sets.BasicChest[tile.TileType] && !TileID.Sets.BasicChest[tileUp.TileType])
							{
								if (!tile.HasTile)
								{
									if (y0 > radiusI * 0.5f + aValue * 5)
									{
										tile.TileType = (ushort)ModContent.TileType<TwilightGrassBlock>();
										tile.HasTile = true;
									}
									if (y0 > radiusI * 0.51f + aValue * 5)
									{
										tile.TileType = (ushort)ModContent.TileType<DarkForestSoil>();
										tile.HasTile = true;
										tile.WallType = (ushort)ModContent.WallType<DarkForestSoilWall_Unsafe>();
									}
								}
							}
						}
					}
				}
			}
			if (TwilightBubbles.Count > 12)
			{
				break;
			}
		}
	}

	private static void BuildTwilightBubbleRooms()
	{
		foreach (var bubble in TwilightBubbles)
		{
			var basePos = bubble.Center;
			int radiusI = (int)bubble.Radius - 15;
			// 泡中暮光森林平台建造零星遗迹
			foreach (int side in new[] { -1, 1 })
			{
				string mapIOPath = GenRand.Next(3) switch
				{
					0 => ModAsset.TF_RelicFarm54x15_Path,
					1 => ModAsset.TF_RelicBuilding23x15_Path,
					_ => ModAsset.TF_RelicGrave18x7_Path,
				};
				var (roomWidth, roomHeight) = ReadForestRoomSize(mapIOPath);
				int x = (int)basePos.X + side * (int)(radiusI * 0.45f) - roomWidth / 2;
				if (x < 100 || x + roomWidth > Main.maxTilesX - 100)
				{
					continue;
				}
				int floorY = FindForestFloor(x, (int)basePos.Y + radiusI / 2, roomWidth, 6);
				if (floorY < 0)
				{
					continue;
				}
				// 球泡遗迹模板的地表线在底部上方两格。
				int top = floorY + 2 - roomHeight;
				QuickBuild(x, top, mapIOPath);
				FillLampWoodChestXYWH(x, top, roomWidth, roomHeight);
				for (int h = -4; h <= roomWidth; h++)
				{
					for (int v = 0; v < 4; v++)
					{
						var tile = SafeGetTile(x + h, floorY + v);
						if (!tile.HasTile)
						{
							tile.TileType = (ushort)ModContent.TileType<TwilightGrassBlock>();
							tile.HasTile = true;
						}
					}
				}
			}

			// 种树
			for (int x0 = -radiusI; x0 <= radiusI; x0++)
			{
				for (int y0 = -radiusI; y0 <= radiusI; y0++)
				{
					int height = GenRand.Next(7, 60);
					Tile tile = SafeGetTile(basePos + new Vector2(x0, y0));
					if (tile.TileType == ModContent.TileType<TwilightGrassBlock>())
					{
						if (GenRand.NextBool(3) && CanPlaceMultiAtTopTowardsUpRight((int)basePos.X + x0 - 3, (int)basePos.Y + y0, 8, height))
						{
							TreePlacer.BuildTwilightTree((int)basePos.X + x0, (int)basePos.Y + y0 - 1, height);
						}
					}
				}
			}
		}
	}

	public static void BuildTwilightLand_Shell(Vector2 basePos, float range)
	{
		const int ShellThickness = 24;
		const int NoiseSize = 1024;
		var shellOffset = new Point(GenRand.Next(NoiseSize), GenRand.Next(NoiseSize));
		var erosionOffset = new Point(GenRand.Next(NoiseSize), GenRand.Next(NoiseSize));

		// 复用每个球泡的噪声偏移，决定残壳多少、开口位置和宽度。
		float resistance = 0.34f + 0.58f * erosionOffset.X / NoiseSize;
		float openingX = 0.58f * ((float)erosionOffset.Y / NoiseSize - 0.5f);
		float openingHalfWidth = 0.18f + 0.11f * shellOffset.X / NoiseSize;

		// 球泡越过世界边界时，将开口偏向地图内侧。
		float leftClip = MathF.Max(0f, range - basePos.X);
		float rightClip = MathF.Max(0f, basePos.X + range - Main.maxTilesX);
		float edgeBias = (leftClip - rightClip) / range;
		openingX = openingX * (1f - MathF.Abs(edgeBias)) + 0.85f * edgeBias;

		// 大球泡使用更大的噪声斑块，减少细碎残壳。
		float scale = MathF.Min(1.15f, 150f / range);
		int pattern = (shellOffset.X * 19 + shellOffset.Y * 31) % NoiseSize;
		float largeScale = (0.78f + 1.15f * pattern / NoiseSize) * scale;
		float detailScale = (2.4f + 1.3f * shellOffset.Y / NoiseSize) * scale;
		var origin = new Vector2(erosionOffset.X + NoiseSize, erosionOffset.Y + NoiseSize);

		int radiusI = (int)range;
		for (int x = -radiusI; x <= radiusI; x++)
		{
			float relativeX = x / range;
			float opening = MathHelper.SmoothStep(0f, 1f, 1f - MathF.Abs(relativeX - openingX) / openingHalfWidth);
			for (int y = -radiusI; y <= radiusI; y++)
			{
				var offset = new Vector2(x, y);
				Vector2 position = basePos + offset;
				if (!ChestSafe(position))
				{
					continue;
				}

				float noise = GetLargeSmokeTexturePixelR(x + shellOffset.X, y + shellOffset.Y);
				float outerRadius = range - noise * 30;
				float innerRadius = outerRadius - ShellThickness;
				float distance = offset.Length();
				if (distance > outerRadius)
				{
					continue;
				}

				Tile tile = SafeGetTile(position);
				if (distance <= innerRadius)
				{
					tile.ClearEverything();
					continue;
				}

				// 从球心高度向上逐渐溶解外壳，缺口处保留原有地形。
				if (y < 0)
				{
					float height = -y / range;
					float transition = MathHelper.SmoothStep(0f, 1f, height / 0.3f);
					float largeNoise = GetLargeSmokeTexturePixelG(origin.X + x * largeScale, origin.Y + y * largeScale);
					float detailNoise = GetLargeSmokeTexturePixelB(origin.X + x * detailScale, origin.Y + y * detailScale);
					float edge = MathF.Abs((distance - innerRadius) * 2f / ShellThickness - 1f);
					float erosion = height + 1.45f * opening + openingX * relativeX
						+ 1.05f * (largeNoise - 0.30f) + 0.6f * (detailNoise - 0.32f) + 0.18f * edge;
					if (erosion * transition >= resistance)
					{
						continue;
					}
				}

				tile.TileType = (ushort)ModContent.TileType<StoneScaleWood>();
				tile.HasTile = true;
			}
		}
	}

	/// <summary>
	/// 中心暮光之地附带遗迹
	/// </summary>
	public static void BuildTwilightRelic()
	{
		int range = GenRand.Next(330, 340);

		// 大轮廓
		BuildTwilightLand_Shell(TwilightRelicCenter, range);

		// 低于某个点位则填满泥土
		int x0CoordPerlin = GenRand.Next(1024);
		int y0CoordPerlin = GenRand.Next(1024);
		int radiusI = range - 20;
		for (int x0 = -radiusI; x0 <= radiusI; x0++)
		{
			for (int y0 = -radiusI; y0 <= radiusI; y0++)
			{
				Tile tile = SafeGetTile(TwilightRelicCenter + new Vector2(x0, y0));
				float aValue = GetLargeSmokeTexturePixelR(x0 + x0CoordPerlin, y0 + y0CoordPerlin);
				if (new Vector2(x0, y0).Length() <= radiusI)
				{
					if (!tile.HasTile)
					{
						if (y0 > radiusI * 0.5f + aValue * 5)
						{
							tile.TileType = (ushort)ModContent.TileType<TwilightGrassBlock>();
							tile.HasTile = true;
						}
						if (y0 > radiusI * 0.51f + aValue * 5)
						{
							tile.TileType = (ushort)ModContent.TileType<DarkForestSoil>();
							tile.HasTile = true;
							tile.WallType = (ushort)ModContent.WallType<DarkForestSoilWall_Unsafe>();
						}
					}
				}
			}
		}
		int centerX = (int)TwilightRelicCenter.X;
		int centerY = (int)TwilightRelicCenter.Y;

		// 风化外壳
		void BuildWeatheredShell(int left, int top, int right, int bottom)
		{
			ushort brick = (ushort)ModContent.TileType<GreenRelicBrick>();
			for (int x = left; x <= right; x++)
			{
				for (int y = top; y <= bottom; y++)
				{
					float noise = GetLargeSmokeTexturePixelR(Math.Abs(x * 4.3f + x0CoordPerlin), Math.Abs(y * 4.3f + y0CoordPerlin));
					if (noise < 0.4f)
					{
						Tile tile = SafeGetTile(x, y);
						tile.TileType = brick;
						tile.HasTile = true;
					}
				}
			}
		}

		// 主塔外壳先于房间和宝箱生成。
		BuildWeatheredShell(centerX - 80, centerY - 103, centerX + 80, centerY + 200);
		BuildWeatheredShell(centerX - 120, centerY + 160, centerX + 120, centerY + 260);
		PlaceRectangleAreaOfBlock(centerX - 75, centerY - 100, centerX + 75, centerY + 230, ModContent.TileType<GreenRelicBrick>());
		PlaceRectangleAreaOfBlock(centerX - 105, centerY + 160, centerX + 105, centerY + 250, ModContent.TileType<GreenRelicBrick>());
		PlaceRectangleAreaOfWall(centerX - 78, centerY - 98, centerX - 24, centerY + 244, ModContent.WallType<GreenRelicWall_Unsafe>());
		PlaceRectangleAreaOfWall(centerX + 24, centerY - 98, centerX + 78, centerY + 244, ModContent.WallType<GreenRelicWall_Unsafe>());

		// 顶部方波
		for (int x = -75; x < 75; x += 20)
		{
			PlaceRectangleAreaOfBlock(centerX + x, centerY - 108, centerX + 10 + x, centerY - 100, ModContent.TileType<GreenRelicBrick>());
		}

		// 种树
		for (int x0 = -radiusI; x0 <= radiusI; x0++)
		{
			for (int y0 = -radiusI; y0 <= radiusI; y0++)
			{
				int height = GenRand.Next(7, 60);
				Tile tile = SafeGetTile(TwilightRelicCenter + new Vector2(x0, y0));
				if (tile.TileType == ModContent.TileType<TwilightGrassBlock>())
				{
					if (GenRand.NextBool(3) && CanPlaceMultiAtTopTowardsUpRight(centerX + x0 - 3, centerY + y0, 8, height))
					{
						TreePlacer.BuildTwilightTree(centerX + x0, centerY + y0 - 1, height);
					}
				}
			}
		}

		// 房间布设
		int directionGate = 1;
		Queue<string> roomNames = new Queue<string>();
		roomNames.Enqueue("Wood");
		roomNames.Enqueue("Water");
		roomNames.Enqueue("Shadow");
		roomNames.Enqueue("Blood");
		roomNames.Enqueue("Rock");
		roomNames.Enqueue("Sand");

		Dictionary<Point, string> rooms = new Dictionary<Point, string>();
		while (roomNames.Count > 0)
		{
			Point pos = new Point(GenRand.Next(2), GenRand.Next(10));
			while (rooms.Keys.Contains(pos) || pos.X != (pos.Y % 2 == 0 ? 1 : 0))
			{
				pos = new Point(GenRand.Next(2), GenRand.Next(10));
			}
			rooms[pos] = roomNames.Dequeue();
		}

		for (int x = 0; x < 3; x++)
		{
			if (x == 1)
			{
				continue;
			}
			for (int y = 0; y < 10; y++)
			{
				int roomOriginX = centerX - 75 + x * 50 + 25;
				int roomOriginY = centerY - 100 + y * 25 + 12;
				bool stairReachable = x == (y % 2 == 0 ? 2 : 0);
				if (!stairReachable)
				{
					PlaceRectangleAreaOfBlock(roomOriginX - 19, roomOriginY - 10, roomOriginX + 18, roomOriginY + 9, ModContent.TileType<GreenRelicBrick>());
					int outsideDirection = x == 0 ? 1 : -1;
					int outsideEdge = x == 0 ? centerX - 80 : centerX + 80;
					int insideEdge = outsideEdge + outsideDirection * 19;
					KillRectangleAreaOfTile(Math.Min(outsideEdge, insideEdge), roomOriginY - 10, Math.Max(outsideEdge, insideEdge), roomOriginY + 9);
					KillRectangleAreaOfWall(Math.Min(outsideEdge, insideEdge), roomOriginY - 10, Math.Max(outsideEdge, insideEdge), roomOriginY + 9);
					int[] pillarOffsets = { 2, 7, 13 };
					int[] pillarWidths = { 2, 3, 3 };
					for (int pillar = 0; pillar < pillarOffsets.Length; pillar++)
					{
						int pillarStart = outsideEdge + outsideDirection * pillarOffsets[pillar];
						int pillarEnd = outsideEdge + outsideDirection * (pillarOffsets[pillar] + pillarWidths[pillar] - 1);
						PlaceRectangleAreaOfWall(Math.Min(pillarStart, pillarEnd), roomOriginY - 10, Math.Max(pillarStart, pillarEnd), roomOriginY + 9, ModContent.WallType<GreenRelicWall_Unsafe>());
					}
					continue;
				}
				KillRectangleAreaOfTile(roomOriginX - 19, roomOriginY - 10, roomOriginX + 18, roomOriginY + 9);

				// 房间通道
				if (y == 9 && directionGate + 1 == x)
				{
					// 外侧大门
					if (directionGate == -1)
					{
						KillRectangleAreaOfTile(roomOriginX - 30, roomOriginY + 2, roomOriginX - 18, roomOriginY + 9);
					}
					else
					{
						KillRectangleAreaOfTile(roomOriginX + 18, roomOriginY + 2, roomOriginX + 30, roomOriginY + 9);
					}
				}

				// 对内侧开门
				if (x == 0)
				{
					KillRectangleAreaOfTile(roomOriginX + 18, roomOriginY + 2, roomOriginX + 31, roomOriginY + 9);
					PlaceRectangleAreaOfBlock(roomOriginX + 19, roomOriginY + 2, roomOriginX + 22, roomOriginY + 6, ModContent.TileType<GreenRelicBrick>());

					PlaceFrameImportantTiles(roomOriginX + 19, roomOriginY + 7, 1, 3, ModContent.TileType<ExquisiteTwilightEucalyptusDoorLocked>());
				}
				if (x == 2)
				{
					KillRectangleAreaOfTile(roomOriginX - 31, roomOriginY + 2, roomOriginX - 18, roomOriginY + 9);
					PlaceRectangleAreaOfBlock(roomOriginX - 22, roomOriginY + 2, roomOriginX - 19, roomOriginY + 6, ModContent.TileType<GreenRelicBrick>());

					PlaceFrameImportantTiles(roomOriginX - 20, roomOriginY + 7, 1, 3, ModContent.TileType<ExquisiteTwilightEucalyptusDoorLocked>());
				}
			}

			foreach (var room in rooms)
			{
				int roomOriginX = centerX - 75 + room.Key.X * 100 + 25;
				int roomOriginY = centerY - 100 + room.Key.Y * 25 + 12;
				string roomName = ModAsset.TCRoom_Rd_00_StoneCave_40x21_Path;
				switch (room.Value)
				{
					case "Wood":
						roomName = ModAsset.TCRoom_Rd_04_Forest_40x21_Path;
						if (room.Key.X > 0)
						{
							roomName = ModAsset.TCRoom_Ld_04_Forest_40x21_Path;
						}
						break;
					case "Water":
						roomName = ModAsset.TCRoom_Rd_03_WaterSluice_40x21_Path;
						if (room.Key.X > 0)
						{
							roomName = ModAsset.TCRoom_Ld_03_WaterSluice_40x21_Path;
						}
						break;
					case "Shadow":
						roomName = ModAsset.TCRoom_Rd_05_DarkDragon_40x21_Path;
						if (room.Key.X > 0)
						{
							roomName = ModAsset.TCRoom_Ld_05_DarkDragon_40x21_Path;
						}
						break;
					case "Blood":
						roomName = ModAsset.TCRoom_Rd_01_BloodyChurch_40x21_Path;
						if (room.Key.X > 0)
						{
							roomName = ModAsset.TCRoom_Ld_01_BloodyChurch_40x21_Path;
						}
						break;
					case "Rock":
						roomName = ModAsset.TCRoom_Rd_00_StoneCave_40x21_Path;
						if (room.Key.X > 0)
						{
							roomName = ModAsset.TCRoom_Ld_00_StoneCave_40x21_Path;
						}
						break;
					case "Sand":
						roomName = ModAsset.TCRoom_Rd_02_Desert_40x21_Path;
						if (room.Key.X > 0)
						{
							roomName = ModAsset.TCRoom_Ld_02_Desert_40x21_Path;
						}
						break;
				}
				QuickBuild(roomOriginX - 20, roomOriginY - 10, roomName);
			}
		}

		// 一层入口，穿过右侧不可达房间向外部开挖缓坡通道
		int entranceInnerX = centerX + 18;
		int entranceOuterX = centerX + 81;
		int entranceFloorY = centerY + 146;
		ushort greenRelicBrick = (ushort)ModContent.TileType<GreenRelicBrick>();
		for (int x = entranceInnerX; x <= entranceOuterX; x++)
		{
			for (int y = entranceFloorY - 11; y <= entranceFloorY; y++)
			{
				Tile tile = SafeGetTile(x, y);
				if (tile.HasTile && tile.TileType == greenRelicBrick)
				{
					tile.HasTile = false;
				}
			}
		}
		var point0 = new Point(entranceOuterX + 1, entranceFloorY);
		int gap_height = CheckSpaceDown(point0) - 1;
		var point1 = point0;
		var point2 = point0;
		point1.Y += gap_height;
		point2.X -= gap_height;
		PlacePolygonAreaOfBlock([point0, point1, point2], -1, 0);

		// 清理中央垂直通道
		KillRectangleAreaOfTile(centerX - 22, centerY - 100 + 12 - 9, centerX + 22, centerY + 146);
		QuickBuild(centerX - 22, centerY + 146 - 74, ModAsset.TwilightCastle_SpiralStairs_Bottom45x75_Path);
		QuickBuild(centerX - 22, centerY + 146 - 74 - 50, ModAsset.TwilightCastle_SpiralStairs_Middle45x50_Path);
		QuickBuild(centerX - 22, centerY + 146 - 74 - 100, ModAsset.TwilightCastle_SpiralStairs_Middle45x50_Path);
		QuickBuild(centerX - 22, centerY + 146 - 74 - 150, ModAsset.TwilightCastle_SpiralStairs_Middle45x50_Path);
		QuickBuild(centerX - 22, centerY + 146 - 74 - 151, ModAsset.TwilightCastle_SpiralStairs_Top45x1_Path);
		// PlaceRectangleAreaOfWall(centerX - 22, centerY - 98, centerX + 22, centerY + 146, ModContent.WallType<GreenRelicWall_Unsafe>());
		PlaceFrameImportantTiles(centerX - 1, centerY + 144, 3, 3, ModContent.TileType<GreenRelicSlotTable>());
		FillTwilightRelicRewards(centerX, centerY, rooms);

		// 副塔 60 * 120
		int directionSubTower = GenRand.NextBool() ? 1 : -1;
		List<Point> connectedRoomCandidates = new List<Point>();
		foreach (Point roomPosition in rooms.Keys)
		{
			if ((roomPosition.Y == 6 || roomPosition.Y == 7) && ((directionSubTower > 0 && roomPosition.X > 0) || (directionSubTower < 0 && roomPosition.X == 0)))
			{
				connectedRoomCandidates.Add(roomPosition);
			}
		}
		Point connectedRoom = connectedRoomCandidates.Count > 0
			? connectedRoomCandidates[GenRand.Next(connectedRoomCandidates.Count)]
			: new Point(directionSubTower > 0 ? 1 : 0, directionSubTower > 0 ? 6 : 7);
		int subTowerCenterX = centerX + directionSubTower * 150;
		int subTowerCenterY = centerY + GenRand.Next(-30, 10);

		// 暮光遗迹风化外壳
		BuildWeatheredShell(subTowerCenterX - 35, subTowerCenterY - 63, subTowerCenterX + 35, subTowerCenterY + 63);
		PlaceRectangleAreaOfBlock(subTowerCenterX - 30, subTowerCenterY - 60, subTowerCenterX + 30, subTowerCenterY + 60, ModContent.TileType<GreenRelicBrick>());
		PlaceRectangleAreaOfWall(subTowerCenterX - 28, subTowerCenterY - 58, subTowerCenterX + 28, subTowerCenterY + 58, ModContent.WallType<GreenRelicWall_Unsafe>());
		for (int x = -30; x < 30; x += 20)
		{
			PlaceRectangleAreaOfBlock(subTowerCenterX + x, subTowerCenterY - 68, subTowerCenterX + 10 + x, subTowerCenterY - 60, ModContent.TileType<GreenRelicBrick>());
		}
		KillRectangleAreaOfTile(subTowerCenterX - 26, subTowerCenterY - 56, subTowerCenterX + 26, subTowerCenterY + 56);

		// 连接廊道
		int subTowerFloor = subTowerCenterY + 56;
		int roomTailX = centerX - 50 + (directionSubTower + 1) * 50 + 19 * directionSubTower;
		int subTowerHeadX = subTowerCenterX - 28 * directionSubTower;
		if (directionSubTower < 0)
		{
			subTowerHeadX -= 1;
		}
		int connectedRoomOriginY = centerY - 100 + connectedRoom.Y * 25 + 12;
		int minX = Math.Min(roomTailX, subTowerHeadX);
		int maxX = Math.Max(roomTailX, subTowerHeadX);
		for (int x = minX; x <= maxX; x++)
		{
			float lerpValue = (x - minX) / (float)(maxX - minX);
			if (directionSubTower > 0)
			{
				lerpValue = 1 - lerpValue;
			}
			float value = (float)Utils.Lerp(subTowerFloor, connectedRoomOriginY + 8, lerpValue);
			PlaceRectangleAreaOfBlock(x, (int)value - 12, x + 1, (int)value + 4, ModContent.TileType<GreenRelicBrick>());
			PlaceRectangleAreaOfWall(x, (int)value - 11, x + 1, (int)value + 3, ModContent.WallType<GreenRelicWall_Unsafe>());
			KillRectangleAreaOfTile(x, (int)value - 8, x + 1, (int)value + 1);
		}

		// 铺设激光网
		for (int x = 0; x < 6; x++)
		{
			for (int y = 0; y < 11; y++)
			{
				int checkX = subTowerCenterX - 25 + x * 10;
				int checkY = subTowerCenterY - 55 + y * 10;
				Tile tile = SafeGetTile(checkX, checkY);
				tile.TileType = (x + y) % 2 == 1 ? (ushort)ModContent.TileType<GreenRelicBrick_Trap>() : (ushort)ModContent.TileType<GreenRelicBrick>();
				tile.HasTile = true;
			}
		}

		// 激光镀层和奖励砖
		for (int x = 0; x < 5; x++)
		{
			for (int y = 0; y < 11; y++)
			{
				int checkX = subTowerCenterX - 20 + x * 10;
				int checkY = subTowerCenterY - 50 + y * 10;
				Tile tile = SafeGetTile(checkX, checkY);
				tile.TileType = (ushort)ModContent.TileType<GreenRelicBrick_Plating>();
				if (x == 2 && y == 0)
				{
					tile.TileType = (ushort)ModContent.TileType<GreenRelicBrick_BonusKey>();
				}
				if (x == 0 && y == 3)
				{
					tile.TileType = (ushort)ModContent.TileType<GreenRelicBrick_BonusKey>();
				}
				if (x == 4 && y == 3)
				{
					tile.TileType = (ushort)ModContent.TileType<GreenRelicBrick_BonusKey>();
				}
				tile.HasTile = true;
				tile.TileFrameX = tile.TileType == (ushort)ModContent.TileType<GreenRelicBrick_Plating>() ? (short)(18 * GenRand.Next(2)) : (short)0;
				if (x == 2 && y == 10)
				{
					List<Item> contents = [new Item(ModContent.ItemType<CelticKeyStone>())];
					contents.AddRange(NormalChestContents());
					WorldGenMisc.PlaceChest(checkX, checkY + 6, ModContent.TileType<RustBronzeTreasureChest_Lock>(), contents, 0);
				}
			}
		}

		// 地下金库
		for (int subY = 0; subY < 50; subY++)
		{
			int y = centerY + subY + 180;
			float lengthX = MathF.Pow(subY / 20f, 0.3f);
			lengthX = Math.Clamp(lengthX, 0, 1);
			KillRectangleAreaOfTile(centerX - (int)(60 * lengthX), y, centerX + (int)(60 * lengthX), y);
		}
		var vaultContents = new List<Item>()
		{
			new Item(ModContent.ItemType<RingOfMatter>()),
			new Item(ModContent.ItemType<GunOfAvarice>()),
		};
		vaultContents.AddRange(NormalChestContents());
		WorldGenMisc.PlaceChest(centerX, centerY + 229, 21, vaultContents, 1);
		for (int x0 = -60; x0 < 61; x0++)
		{
			int y = centerY + 180;
			for (int y0 = 10; y0 < 50; y0++)
			{
				Tile tile = SafeGetTile(centerX + x0, y + y0);
				if (!tile.HasTile)
				{
					float height = 0.15f;
					float value = Math.Abs(x0) * height + GenRand.NextFloat(1f);
					if (y0 > value + 50 - 60 * height)
					{
						tile.TileType = TileID.GoldCoinPile;
						tile.HasTile = true;
					}
				}
			}
		}
	}

	/// <summary>
	/// Fill each themed chest with its primary and one unique, randomly assigned secondary reward.
	/// </summary>
	private static void FillTwilightRelicRewards(int centerX, int centerY, Dictionary<Point, string> rooms)
	{
		var themedRewards = new Dictionary<string, int>
		{
			["Wood"] = ModContent.ItemType<WiltedForestLamp>(),
			["Water"] = ModContent.ItemType<DivineAscend>(),
			["Shadow"] = ModContent.ItemType<MagicOfLightAndShadow>(),
			["Blood"] = ModContent.ItemType<BloodySwamp>(),
			["Rock"] = ModContent.ItemType<RockQuake>(),
			["Sand"] = ModContent.ItemType<SpringOfQuicksand>(),
		};
		// 六件副奖励无放回分配，每个主题房间一件，每个世界各一件。
		var secondaryRewards = new List<int>
		{
			ModContent.ItemType<MechanismHalberd>(),
			ModContent.ItemType<BloodTearCrystalCrown>(),
			ModContent.ItemType<CelesteStoneWaistPendant>(),
			ModContent.ItemType<SpikedParma>(),
			ModContent.ItemType<DarkMassacreDagger>(),
			ModContent.ItemType<CyanVineRing>(),
		};
		var targets = new List<(Chest Chest, int Primary)>();
		for (int side = 0; side < 2; side++)
		{
			for (int floor = 0; floor < 10; floor++)
			{
				bool themed = rooms.TryGetValue(new Point(side, floor), out string room);
				if (!themed)
				{
					continue;
				}
				int reward = themedRewards[room];
				int roomX = centerX - 50 + side * 100;
				int roomY = centerY - 88 + floor * 25;
				Chest target = Main.chest.FirstOrDefault(chest => chest != null
					&& chest.x >= roomX - 20 && chest.x < roomX + 20
					&& chest.y >= roomY - 10 && chest.y < roomY + 10
					&& Main.tile[chest.x, chest.y].HasTile
					&& TileID.Sets.BasicChest[Main.tile[chest.x, chest.y].TileType]);
				if (target == null || target.item.Any(item => item != null && !item.IsAir))
				{
					throw new InvalidOperationException($"Missing or occupied relic reward chest in themed room {room} at {side},{floor}.");
				}
				targets.Add((target, reward));
			}
		}
		if (targets.Count != secondaryRewards.Count)
		{
			throw new InvalidOperationException($"Expected {secondaryRewards.Count} themed relic chests, found {targets.Count}.");
		}
		foreach (var (target, reward) in targets)
		{
			int secondaryIndex = WorldGen.genRand.Next(secondaryRewards.Count);
			List<Item> contents = new() { new Item(reward), new Item(secondaryRewards[secondaryIndex]) };
			secondaryRewards.RemoveAt(secondaryIndex);
			contents.AddRange(NormalChestContents());
			for (int slot = 0; slot < contents.Count; slot++)
			{
				target.item[slot] = contents[slot];
			}
		}
	}

	/// <summary>
	/// Smooth whole stratum.
	/// </summary>
	public static void SmoothYggdrasilTown()
	{
		// SmoothTile_XXYY(0, (int)(Main.maxTilesY * 0.9), Main.maxTilesX, Main.maxTilesY);
		for (int x = 0; x < Main.tile.Width - 20; x++)
		{
			for (int y = TownTop; y < Main.tile.Height - 20; y++)
			{
				var tile = SafeGetTile(x, y);
				if (tile.HasTile && tile.TileType == ModContent.TileType<StoneScaleWood>())
				{
					List<Point> points = BFSContinueTile(new Point(x, y), false, 6);
					if (points.Count <= 5)
					{
						foreach (var pos in points)
						{
							if (pos.Y >= TownTop)
							{
								SafeGetTile(pos).HasTile = false;
							}
						}
					}
				}
			}
		}
	}

	/// <summary>
	/// 建造暮光之地火柴盒
	/// </summary>
	private static void BuildTwilightCellRoom(Point candidate)
	{
		int x = candidate.X;
		string mapIOPath = GenRand.Next(5) switch
		{
			0 => ModAsset.TF_RelicStitedBuilding26x20_Path,
			1 => ModAsset.TF_RelicStitedBuilding26x23_Path,
			2 => ModAsset.TF_RelicStitedBuilding26x19_Path,
			3 => ModAsset.TF_RelicStitedBuilding23x20_Path,
			_ => ModAsset.TF_RelicStitedBuilding24x19_Path,
		};
		var (roomWidth, roomHeight) = ReadForestRoomSize(mapIOPath);
		if (x < 50 || x + roomWidth > Main.maxTilesX - 50)
		{
			return;
		}

		int halfWidth = roomWidth / 2;
		int y = FindForestFloor(x, candidate.Y, roomWidth, searchRange: 20);
		if (y < 0 || OverlapsTwilightBubble(x, y - roomHeight, roomWidth, roomHeight + 1))
		{
			return;
		}

		bool canBuild = CheckSpaceUp(x + halfWidth, y - roomHeight) >= 5
			&& To100NearestTileTypeBlockDistance(x, y, ModContent.TileType<TwilightGrassBlock>()) <= 50
			&& ChestSafeArea(x, y - roomHeight, roomWidth - 1, roomHeight);
		bool leftwall = SafeGetTile(x, y - roomHeight).wall == ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
		bool rightwall = SafeGetTile(x + roomWidth, y - roomHeight).wall == ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
		if (canBuild)
		{
			QuickBuild(x, y - roomHeight, mapIOPath);
			FillTwilightChestXYWH(x, y - roomHeight, roomWidth, roomHeight);
			if (leftwall)
			{
				for (int i = x; i <= x + halfWidth; i++)
				{
					for (int j = y - roomHeight; j <= y; j++)
					{
						var tile = SafeGetTile(i, j);
						if (tile.WallType <= WallID.None)
						{
							tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
						}
					}
				}
			}
			if (rightwall)
			{
				for (int i = x + halfWidth; i <= x + roomWidth; i++)
				{
					for (int j = y - roomHeight; j <= y; j++)
					{
						var tile = SafeGetTile(i, j);
						if (tile.WallType <= WallID.None)
						{
							tile.WallType = (ushort)ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
						}
					}
				}
			}

			// Lengthen the post of cell rooms
			int maxHeight = GenRand.Next(10, 30);
			for (int i = x; i <= x + roomWidth; i++)
			{
				var tile = SafeGetTile(i, y - 2);
				if (tile.TileType == TileID.WoodenBeam)
				{
					for (int j = 0; j < 30; j++)
					{
						var tile2 = SafeGetTile(i, y + j);
						if (tile2.HasTile && tile2.TileType != TileID.WoodenBeam)
						{
							break;
						}
						else
						{
							if (ChestSafe(i, y + j))
							{
								tile2.TileType = TileID.WoodenBeam;
								tile2.HasTile = true;
							}
						}
						if (j >= maxHeight)
						{
							int leftDis = CheckSpaceLeft(i, y + j + 1);
							int rightDis = CheckSpaceRight(i, y + j + 1);
							if (leftDis > rightDis)
							{
								for (int h = 0; h < 100; h++)
								{
									var tile3 = SafeGetTile(i + h, y + j);
									if (tile3.HasTile && tile2.TileType != TileID.WoodenBeam)
									{
										break;
									}
									else
									{
										if (ChestSafe(i + h, y + j))
										{
											tile3.TileType = (ushort)ModContent.TileType<TwilightEucalyptusWood>();
											tile3.HasTile = true;
										}
									}
								}
							}
							else
							{
								for (int h = 0; h < 100; h++)
								{
									var tile3 = SafeGetTile(i - h, y + j);
									if (tile3.HasTile && tile2.TileType != TileID.WoodenBeam)
									{
										break;
									}
									else
									{
										if (ChestSafe(i - h, y + j))
										{
											tile3.TileType = (ushort)ModContent.TileType<TwilightEucalyptusWood>();
											tile3.HasTile = true;
										}
									}
								}
							}
							break;
						}
					}
				}
			}
		}
	}

	/// <summary>
	/// 生成一个灯塔木森林环境专属的宝箱
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	public static void PlaceLampWoodBiomeChest(int x, int y)
	{
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				Tile tile = SafeGetTile(i + x, y - j);
				if (tile.HasTile)
				{
					tile.ClearEverything();
				}
			}
		}

		int type = ModContent.TileType<LampWood_Chest>();
		WorldGenMisc.PlaceChest(x, y, (ushort)type, LampWoodChestContents());
	}

	public static List<Item> LampWoodChestContents()
	{
		List<Item> chestContents = new List<Item>();
		int mainItem = WorldGen.genRand.Next(7);

		// 尽可能出现不同奖励
		switch (mainItem)
		{
			case 0:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<AmberMagicOrb>(), 1));
				break;
			case 1:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<YggdrasilAmberLaser>(), 1));
				break;
			case 2:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<SevenShotGun>(), 1));
				break;
			case 3:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<YggdrasilStoneGyroscope>(), 1));
				break;
			case 4:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<LampWoodPollenBottle>(), 1));
				break;
			case 5:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<CelticSeal>(), 1));
				break;
			case 6:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<ConcealSpell>(), 1));
				break;
		}

		chestContents.AddRange(NormalChestContents(includeMaterials: false));
		return chestContents;
	}

	/// <summary>
	/// Generate a list of item to fill a twilight cell room chest.
	/// </summary>
	/// <returns></returns>
	public static List<Item> TwilightNormalChestContents()
	{
		List<Item> chestContents = new List<Item>();
		int mainItem = WorldGen.genRand.Next(7);

		// 尽可能出现不同奖励
		switch (mainItem)
		{
			case 0:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<LampWoodSeed>(), 1));
				break;
			case 1:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<RecoveryBand>(), 1));
				break;
			case 2:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<GlowstickLauncher>(), 1));
				break;
			case 3:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<NightfireStaff>(), 1));
				break;
			case 4:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<MidwinterNightmare>(), 1));
				break;
			case 5:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<HexaCrystalStaff>(), 1));
				break;
			case 6:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<TwilightRod>(), 1));
				break;
		}
		if (WorldGen.genRand.NextBool(5))
		{
			chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<TwilightCrystalMill_Item>(), 1));
		}
		chestContents.AddRange(NormalChestContents());
		return chestContents;
	}

	/// <summary>
	/// Generate a list of item to fill a twilight cell room chest.
	/// </summary>
	/// <returns></returns>
	public static List<Item> SubmineChestContents()
	{
		List<Item> chestContents = new List<Item>();
		int mainItem = WorldGen.genRand.Next(5);

		// 尽可能出现不同奖励
		switch (mainItem)
		{
			case 0:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<OldPickaxe>(), 1));
				break;
			case 1:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<ShacklesBall>(), 1));
				break;
			case 2:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<SkullCollection>(), 1));
				break;
			case 3:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<FragmentsOfWreckage>(), 1));
				break;
			case 4:
				chestContents.Add(new Item(setDefaultsToType: ModContent.ItemType<FuneraryGoods>(), 1));
				break;
		}
		chestContents.AddRange(NormalChestContents());
		return chestContents;
	}

	/// <summary>
	/// Generate a list of item to fill a stone bridge chest.
	/// </summary>
	/// <returns></returns>
	public static List<Item> BridgeChestContents()
	{
		int[] primaryItems =
		[
			ModContent.ItemType<ForsakenBoots>(),
			ModContent.ItemType<FlappedHangGlider>(),
			ModContent.ItemType<OldPortableLamp>(),
			ModContent.ItemType<RustSlingshot>(),
		];
		int[] secondaryItems =
		[
			ModContent.ItemType<RuinTorch_Item>(),
			ModContent.ItemType<StoneJavelin>(),
		];
		var random = WorldGen.genRand;
		List<Item> chestContents = [new Item(primaryItems[random.Next(primaryItems.Length)])];
		int secondaryCount = random.Next(1, 3);
		for (int i = 0; i < secondaryCount; i++)
		{
			int selected = random.Next(i, secondaryItems.Length);
			(secondaryItems[i], secondaryItems[selected]) = (secondaryItems[selected], secondaryItems[i]);
			chestContents.Add(new Item(secondaryItems[i], random.Next(16, 33)));
		}

		if (random.Next(2) == 0)
		{
			chestContents.Add(new Item(ItemID.SilverCoin, random.Next(10, 30)));
		}
		if (random.Next(2) == 0)
		{
			chestContents.Add(new Item(ItemID.LesserHealingPotion, random.Next(3, 6)));
		}
		if (random.Next(3) < 2)
		{
			chestContents.Add(new Item(ItemID.RecallPotion, random.Next(3, 6)));
		}
		if (random.Next(3) < 2)
		{
			int[] potions = [ModContent.ItemType<ScalePotion>(), ModContent.ItemType<GuidePotion>(), ModContent.ItemType<RayPotion>(), ModContent.ItemType<JumpPotion>(), ItemID.MiningPotion, ItemID.BuilderPotion];
			chestContents.Add(new Item(potions[random.Next(potions.Length)], random.Next(1, 3)));
		}
		if (random.NextBool(2))
		{
			int ammo = random.NextBool(2) ? ModContent.ItemType<LightArrow>() : ModContent.ItemType<LightBullet>();
			chestContents.Add(new Item(ammo, random.Next(25, 51)));
		}
		if (random.NextBool(7))
		{
			chestContents.Add(new Item(ItemID.HerbBag, random.Next(1, 4)));
		}
		chestContents.Add(new Item(ModContent.ItemType<NylonRope_Item>(), random.Next(70, 151)));
		return chestContents;
	}

	public static List<Item> NormalChestContents(bool includeMaterials = true)
	{
		var random = WorldGen.genRand;
		List<Item> contents = [new Item(ModContent.ItemType<NylonRope_Item>(), random.Next(70, 151))];
		if (random.NextBool(5))
		{
			contents.Add(new Item(ItemID.GoldCoin, random.Next(1, 3)));
		}

		// 各补给池独立判定；同池等概率选一种。数量上限包含在内。
		if (random.NextBool(2))
		{
			int[] ranged = [ModContent.ItemType<LightArrow>(), ModContent.ItemType<LightBullet>(), ModContent.ItemType<StoneJavelin>()];
			int selected = random.Next(ranged.Length);
			int stack = selected == 2 ? random.Next(16, 33) : random.Next(25, 51);
			contents.Add(new Item(ranged[selected], stack));
		}
		if (random.NextBool(2))
		{
			contents.Add(new Item(ModContent.ItemType<RuinTorch_Item>(), random.Next(10, 21)));
		}
		if (random.NextBool(2))
		{
			contents.Add(new Item(ItemID.LesserHealingPotion, random.Next(3, 6)));
		}
		if (random.Next(3) < 2)
		{
			contents.Add(new Item(ItemID.RecallPotion, random.Next(2, 5)));
		}
		if (random.Next(3) < 2)
		{
			int[] potions = [ModContent.ItemType<GuidePotion>(), ModContent.ItemType<RayPotion>(), ModContent.ItemType<JumpPotion>(), ModContent.ItemType<ScalePotion>(), ItemID.MiningPotion, ItemID.SpelunkerPotion, ItemID.HunterPotion, ItemID.WaterWalkingPotion];
			contents.Add(new Item(potions[random.Next(potions.Length)], random.Next(1, 3)));
		}
		if (random.NextBool(2))
		{
			int glowstick = random.NextBool(5) ? ItemID.StickyGlowstick : ItemID.Glowstick;
			contents.Add(new Item(glowstick, random.Next(20, 61)));
		}
		if (random.NextBool(7))
		{
			contents.Add(new Item(ItemID.HerbBag, random.Next(1, 4)));
		}
		if (includeMaterials)
		{
			if (random.NextBool(5))
			{
				contents.Add(new Item(ModContent.ItemType<EldamberItem>(), random.Next(5, 15)));
			}
			if (random.NextBool(5))
			{
				contents.Add(new Item(ModContent.ItemType<CyanVineOre>(), random.Next(15, 75)));
			}
		}
		return contents;
	}

	/// <summary>
	/// 生成一个暮光林地遗迹专属的宝箱
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	public static void PlaceTwilightLegacyBiomeChest(int x, int y)
	{
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				Tile tile = SafeGetTile(i + x, y - j);
				if (tile.HasTile)
				{
					tile.ClearEverything();
				}
			}
		}
		List<Item> chestContents = new List<Item>();
		if (TwilightBonusList.Count > 0)
		{
			int mainItem = WorldGen.genRand.Next(TwilightBonusList.Count);

			// 尽可能出现不同奖励
			chestContents.Add(new Item(setDefaultsToType: TwilightBonusList[mainItem], 1));
			TwilightBonusList.RemoveAt(mainItem);
		}

		// 金币
		if (WorldGen.genRand.NextBool(4))
		{
			chestContents.Add(new Item(setDefaultsToType: ItemID.GoldCoin, WorldGen.genRand.Next(3, 12)));
		}

		// 宝石
		for (int i = 0; i < 4; i++)
		{
			if (WorldGen.genRand.NextBool(12))
			{
				chestContents.Add(new Item(setDefaultsToType: VanillaJuniorGems[GenRand.Next(VanillaJuniorGems.Count)], WorldGen.genRand.Next(15, WorldGen.genRand.Next(17, WorldGen.genRand.Next(19, 75)))));
			}
		}

		// 绳子
		chestContents.Add(new Item(setDefaultsToType: ItemID.Rope, WorldGen.genRand.Next(70, 151)));

		// 药水
		int potionType = 1;
		switch (WorldGen.genRand.Next(5))
		{
			case 0:
				potionType = ItemID.WarmthPotion;
				break;
			case 1:
				potionType = ItemID.GillsPotion;
				break;
			case 2:
				potionType = ItemID.WaterWalkingPotion;
				break;
			case 3:
				potionType = ItemID.SpelunkerPotion;
				break;
			case 4:
				potionType = ItemID.MiningPotion;
				break;
		}
		chestContents.Add(new Item(setDefaultsToType: potionType, WorldGen.genRand.Next(1, 4)));
		if (WorldGen.genRand.NextBool(7))
		{
			chestContents.Add(new Item(setDefaultsToType: ItemID.HerbBag, WorldGen.genRand.Next(1, 4)));
		}
		if (WorldGen.genRand.NextBool(2))
		{
			if (WorldGen.genRand.NextBool(5))
			{
				chestContents.Add(new Item(setDefaultsToType: ItemID.StickyGlowstick, WorldGen.genRand.Next(20, 61)));
			}
			else
			{
				chestContents.Add(new Item(setDefaultsToType: ItemID.Glowstick, WorldGen.genRand.Next(20, 61)));
			}
		}
		int type = 21;

		WorldGenMisc.PlaceChest(x, y, (ushort)type, chestContents, 0);
	}

	public static void AddTwilightLegacyBonusContain(List<int> bonus, int times = 1)
	{
		List<int> potentialList = new List<int>()
		{
			ItemID.CobaltShield,
			ItemID.LuckyHorseshoe,
			ItemID.Spear,
			ItemID.AnkletoftheWind,
			ItemID.Trident,
			ItemID.DivingHelmet,
			ItemID.FeralClaws,
			ItemID.Shackle,
			ItemID.Handgun,
			ItemID.AquaScepter,
			ItemID.Starfury,
			ItemID.Vilethorn,
			ItemID.CrimsonRod,
			ItemID.Harpoon,
			ItemID.SlimeStaff,
			ItemID.CloudinaBottle,
			ItemID.BandofRegeneration,
			ItemID.HermesBoots,
			ItemID.BandofStarpower,
			ItemID.Aglet,
			ItemID.Compass,
			ItemID.Flipper,
			ItemID.ShinyRedBalloon,
			ItemID.DepthMeter,
			ItemID.Umbrella,
		};

		for (int i = 0; i < times; i++)
		{
			bonus.Add(potentialList[GenRand.Next(potentialList.Count)]);
		}
	}

	private static void ScatterStoneBridgePotsAlongPillars(List<(Vector2 Center, int Radius)> samples, int targetCount, int stoneType)
	{
		if (samples.Count == 0 || targetCount <= 0)
		{
			return;
		}

		int potType = ModContent.TileType<StoneBridge_Pot>();
		int placed = 0;
		for (int attempt = 0; attempt < targetCount * 80 && placed < targetCount; attempt++)
		{
			(Vector2 center, int radius) = samples[GenRand.Next(samples.Count)];
			int reach = Math.Max(radius, 40);
			int x = (int)center.X + GenRand.Next(-reach, reach + 1);
			int y = (int)center.Y + GenRand.Next(-reach, reach + 1);
			if (!TryFindLocalPotGround(x, y, 20, tile => tile.TileType == stoneType, out int groundY))
			{
				continue;
			}
			if (!CanPlaceStoneBridgePot(x, groundY))
			{
				continue;
			}
			PlaceFrameImportantTilesAbove(x, groundY, 1, 2, potType, GenRand.Next(5) * 18);
			placed++;
		}
	}

	private static void ScatterStoneBridgePots(int left, int right, int top, int bottom, int targetCount, Func<Tile, bool> isGround, Func<int, int, bool> allow = null)
	{
		if (right <= left || bottom <= top || targetCount <= 0)
		{
			return;
		}

		int potType = ModContent.TileType<StoneBridge_Pot>();
		int placed = 0;
		for (int attempt = 0; attempt < targetCount * 80 && placed < targetCount; attempt++)
		{
			int x = GenRand.Next(left, right);
			int y = GenRand.Next(top, bottom);
			if (!TryFindLocalPotGround(x, y, 20, isGround, out int groundY))
			{
				continue;
			}
			if (groundY < top || groundY >= bottom)
			{
				continue;
			}
			if (allow != null && !allow(x, groundY))
			{
				continue;
			}
			if (!CanPlaceStoneBridgePot(x, groundY))
			{
				continue;
			}
			PlaceFrameImportantTilesAbove(x, groundY, 1, 2, potType, GenRand.Next(5) * 18);
			placed++;
		}
	}

	/// <summary>
	/// 1x2 石桥罐需要一整格实心、非半砖的地面，并且上方两格是空的。
	/// </summary>
	private static bool CanPlaceStoneBridgePot(int x, int y)
	{
		if (!CanPlaceMultiAtTopTowardsUpRight(x, y, 1, 2))
		{
			return false;
		}

		Tile ground = Main.tile[x, y];
		return Main.tileSolid[ground.TileType] && !ground.IsHalfBlock && !ground.IsActuated;
	}

	/// <summary>
	/// 从采样点向下寻找近处地面，不向上穿透整块实心地形。
	/// </summary>
	private static bool TryFindLocalPotGround(int x, int y, int maxDown, Func<Tile, bool> isGround, out int groundY)
	{
		groundY = y;
		for (int d = 0; d <= maxDown; d++)
		{
			Tile tile = SafeGetTile(x, y + d);
			if (!tile.HasTile)
			{
				continue;
			}
			if (!isGround(tile))
			{
				return false;
			}
			groundY = y + d;
			return true;
		}
		return false;
	}
}
