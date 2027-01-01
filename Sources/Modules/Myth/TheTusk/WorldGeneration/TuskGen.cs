using Everglow.Myth.Common;
using Everglow.Myth.TheFirefly.WorldGeneration;
using Everglow.Myth.TheTusk.Tiles;
using SubworldLibrary;
using Terraria.DataStructures;
using Terraria.Graphics.Effects;
using Terraria.IO;
using Terraria.ModLoader.IO;
using Terraria.ObjectData;
using Terraria.WorldBuilding;

namespace Everglow.Myth.TheTusk.WorldGeneration;

public class TuskGen : ModSystem
{
	private const int ArrayRadius = 30;
	private const int ArrayDepth = 12;
	private const TileDataType Foreground = TileDataType.Tile | TileDataType.TilePaint | TileDataType.Slope | TileDataType.Actuator;

	public static void QuickBuild(int x, int y, string Path)
	{
		var mapIO = new Commons.TileHelper.MapIO(x, y);

		mapIO.Read(ModIns.Mod.GetFileStream("Myth/" + Path));

		var it = mapIO.GetEnumerator();
		while (it.MoveNext())
		{
			WorldGen.SquareTileFrame(it.CurrentCoord.X, it.CurrentCoord.Y);
			WorldGen.SquareWallFrame(it.CurrentCoord.X, it.CurrentCoord.Y);
		}
	}

	/// <summary>
	/// 判定是否开启地形
	/// </summary>
	/// <returns></returns>
	public static bool TuskLandActive()
	{
		if (!SubworldSystem.IsActive<TuskWorld>())
		{
			return false;
		}
		else
		{
			return true;
		}
	}

	internal float TuskS = 0;

	public override void ModifySunLightColor(ref Color tileColor, ref Color backgroundColor)
	{
		if (TuskLandActive())
		{
			if (TuskS < 1)
			{
				TuskS += 0.01f;
			}
			else
			{
				TuskS = 1f;
			}

			if (!SkyManager.Instance["TuskSky"].IsActive())
			{
				SkyManager.Instance.Activate("TuskSky");
			}
		}
		else
		{
			if (TuskS > 0)
			{
				TuskS -= 0.01f;
			}
			else
			{
				TuskS = 0;
			}
			if (SkyManager.Instance["TuskSky"].IsActive())
			{
				SkyManager.Instance.Deactivate("TuskSky");
			}
		}
		tileColor *= 1 - TuskS * 0.4f;
		tileColor.G = (byte)(tileColor.G * (1 - TuskS * 0.4f));
		tileColor.B = (byte)(tileColor.B * (1 - TuskS * 0.4f));
		backgroundColor *= 1 - TuskS * 0.4f;
		backgroundColor.A = 255;
	}

	internal class WorldTuskLandGenPass : GenPass
	{
		public WorldTuskLandGenPass()
			: base("TuskLand", 500)// TODO:给大地安装血肉之颌
		{
		}

		public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
		{
			progress.Message = Terraria.Localization.Language.GetTextValue("Mods.Everglow.WorldGen.TuskTable");
			Point point = GetFlattenPoint();
			BuildTuskArray(point.X, point.Y);
		}
	}

	internal class SubWorldTuskLandGenPass : GenPass
	{
		public SubWorldTuskLandGenPass()
			: base("TuskLand", 500)// TODO:给大地安装血肉之颌
		{
		}

		public override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
		{
			Main.statusText = Terraria.Localization.Language.GetTextValue("Mods.Everglow.WorldGen.TuskTable");
			BuildTuskLand();
			Main.spawnTileX = 150;
			Main.spawnTileY = 220;
		}
	}

	public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
	{
		tasks.Add(new WorldTuskLandGenPass());
	}

	public override void ClearWorld()
	{
		ModContent.GetInstance<BloodyMossWheel>()?.ResetPuzzle();
		ModContent.GetInstance<BloodyMossWheelFinished>()?.ResetPortal();
	}

	/// <summary>
	/// 地形中心坐标
	/// </summary>
	public int tuskCenterX = 250;

	public int tuskCenterY = 380;

	/// <summary>
	/// 这里偷懒,用固定点标记獠牙的生物群系
	/// </summary>
	/// <param name="tag"></param>
	public override void SaveWorldData(TagCompound tag)
	{
		tag["TUSKcenterX"] = tuskCenterX;
		tag["TUSKcenterY"] = tuskCenterY;
	}

	public override void LoadWorldData(TagCompound tag)
	{
		tuskCenterX = tag.GetAsInt("TUSKcenterX");
		tuskCenterY = tag.GetAsInt("TUSKcenterY");
	}

	/// <summary>
	/// 原版方法,让物块边缘自然
	/// </summary>
	/// <param name="Shapepath"></param>
	/// <param name="a"></param>
	/// <param name="b"></param>
	/// <param name="type"></param>
	public static void ShapeTile(string Shapepath, int a, int b, int type)
	{
		var imageData = ImageReader.Read("Everglow/Myth/TheTusk/WorldGeneration/" + Shapepath);
		imageData.ProcessPixelRows(accessor =>
		{
			for (int y = 0; y < accessor.Height; y++)
			{
				var pixelRow = accessor.GetRowSpan(y);
				if (y + b < 20)
				{
					continue;
				}

				if (y + b > Main.maxTilesY - 20)
				{
					break;
				}

				for (int x = 0; x < pixelRow.Length; x++)
				{
					if (x + a < 20)
					{
						continue;
					}

					if (x + a > Main.maxTilesX - 20)
					{
						break;
					}

					ref var pixel = ref pixelRow[x];
					Tile tile = Main.tile[x + a, y + b];
					switch (type)// 21是箱子
					{
						case 0:
							if (pixel.R == 255 && pixel.G == 0 && pixel.B == 0)
							{
								if (tile.TileType != TileID.Containers && Main.tile[x + a, y + b - 1].TileType != TileID.Containers)
								{
									tile.ClearEverything();
								}
							}
							break;

						case 1:
							var Plc = new Vector2[30];
							var Plc2 = new Vector2[60];
							if (pixel.R == 158 && pixel.G == 26 && pixel.B == 37)
							{
								if (tile.TileType != TileID.Containers && Main.tile[x + a, y + b - 1].TileType != TileID.Containers)
								{
									tile.TileType = (ushort)ModContent.TileType<TuskFlesh>();
									tile.HasTile = true;
								}
							}
							if (pixel.R == 91 && pixel.G == 27 && pixel.B == 52)
							{
								if (tile.TileType != TileID.Containers && Main.tile[x + a, y + b - 1].TileType != TileID.Containers)
								{
									tile.TileType = TileID.BoneBlock;
									tile.HasTile = true;
								}
							}
							if (pixel.R == 255 && pixel.G == 0 && pixel.B == 0)
							{
								if (tile.TileType != TileID.Containers && Main.tile[x + a, y + b - 1].TileType != TileID.Containers)
								{
									tile.TileType = (ushort)ModContent.TileType<AbTuskFlesh>();
									tile.HasTile = true;
								}
							}
							break;

						case 2:
							if (pixel.R == 96 && pixel.G == 8 && pixel.B == 14)
							{
								if (tile.TileType != TileID.Containers && Main.tile[x + a, y + b - 1].TileType != TileID.Containers)
								{
									tile.WallType = (ushort)ModContent.WallType<Walls.BloodyStoneWall>();
								}
							}
							break;
					}
				}
			}
		});
	}

	/// <summary>
	/// 主要程序
	/// </summary>
	public static void BuildTuskLand()
	{
		int a = 130;
		int b = 200;
		ShapeTile("BloodPlat.bmp", a, b, 1);
		ShapeTile("BloodPlatWall.bmp", a, b, 2);
		SmoothTuskTile(a, b, 160, 80);
		TuskGen tuskGen = ModContent.GetInstance<TuskGen>();
		tuskGen.tuskCenterX = a + 80;
		tuskGen.tuskCenterY = b + 10;
	}

	public static Point GetFlattenPoint()
	{
		Point fallback = new(Main.maxTilesX / 3, 600);
		int bestScore = int.MinValue;
		for (int times = 0; times < 200; times++)
		{
			int x = WorldGen.genRand.Next(400, Main.maxTilesX - 399);
			int y = 200;
			while (y < Main.rockLayer)
			{
				y++;
				if (Main.tile[x, y].HasTile)
				{
					break;
				}
			}
			if (!Main.tile[x, y].HasTile)
			{
				continue;
			}
			int score = 0;
			for (int i = -20; i < 21; i++)
			{
				for (int j = -20; j < 21; j++)
				{
					if (new Vector2(i, j).Length() <= 20)
					{
						Tile tile = Main.tile[x + i, y + j];
						if (tile.HasTile)
						{
							score += j;
						}
						else
						{
							score -= j;
						}
					}
				}
			}

			if (score <= bestScore || !CanClearSite(x, y + ArrayDepth))
			{
				continue;
			}
			if (score > 6000)
			{
				return new Point(x, y);
			}
			bestScore = score;
			fallback = new Point(x, y);
		}
		return fallback;
	}

	// 避开有存档数据的物件及其支撑格，不能只清掉其中几格。
	private static bool CanClearSite(int x, int y)
	{
		for (int i = x - ArrayRadius; i <= x + ArrayRadius; i++)
		{
			for (int j = y - ArrayRadius; j <= y + ArrayRadius; j++)
			{
				var tile = Main.tile[i, j];
				if (!tile.HasTile)
				{
					continue;
				}
				int type = tile.TileType;
				if (TileID.Sets.IsAContainer[type] || TileID.Sets.BasicChest[type] || TileID.Sets.BasicDresser[type]
					|| Main.tileSign[type] || TileEntity.ByPosition.ContainsKey(new Point16(i, j))
					|| (Main.tileFrameImportant[type] && TileEntity.ByPosition.ContainsKey(TileObjectData.TopLeft(i, j))))
				{
					return false;
				}
			}
		}
		return true;
	}

	// 先按原始地形清理植被和多格物件，避免改写地形时切断树干或覆盖物件帧坐标。
	private static void ClearSiteObjects(int x, int y)
	{
		static bool Inside(int dx, int dy) => dx * dx + dy * dy < ArrayRadius * ArrayRadius;

		for (int i = -ArrayRadius; i <= ArrayRadius; i++)
		{
			for (int j = -ArrayRadius; j <= ArrayRadius; j++)
			{
				var tile = Main.tile[x + i, y + j];
				if (!tile.HasTile)
				{
					continue;
				}

				ushort type = tile.TileType;
				bool vine = TileID.Sets.IsVine[type];
				bool tree = TileID.Sets.IsATreeTrunk[type] || type == TileID.PalmTree;
				bool plant = tree || vine || type is TileID.Cactus or TileID.Bamboo;
				bool losesSupport = (plant || TileID.Sets.ReplaceTileBreakUp[type]) && Inside(i, j + (vine ? -1 : 1));
				if (!Inside(i, j) && !losesSupport)
				{
					continue;
				}

				if (tree && type < TileID.Count)
				{
					// GetTreeBottom 根据树枝的帧定位树干，返回树根下的地面坐标。
					WorldGen.GetTreeBottom(x + i, y + j, out int tx, out int ty);
					var root = Main.tile[tx, ty - 1];
					if (root.HasTile && root.TileType == type)
					{
						WorldGen.KillTile(tx, ty - 1, noItem: true);
					}
				}
				else if (tree || type == TileID.Cactus)
				{
					// 模组树和仙人掌不一定使用原版树木帧。
					foreach (var point in TileUtils.BFSContinueTile(new Point(x + i, y + j), false, int.MaxValue, [type]))
					{
						Main.tile[point.X, point.Y].Clear(Foreground);
					}
				}
				else if (vine || type == TileID.Bamboo)
				{
					// 只清掉失去支撑的部分，保留边界外仍有支撑的藤蔓和竹子。
					for (int row = y + j; WorldGen.InWorld(x + i, row); row += vine ? 1 : -1)
					{
						var part = Main.tile[x + i, row];
						if (!part.HasTile || !(vine ? TileID.Sets.IsVine[part.TileType] : part.TileType == type))
						{
							break;
						}
						part.Clear(Foreground);
					}
				}
				else if (Main.tileFrameImportant[type] || TileID.Sets.ReplaceTileBreakUp[type])
				{
					ClearObject(x + i, y + j, type);
				}
			}
		}
	}

	private static void ClearObject(int x, int y, ushort type)
	{
		var tile = Main.tile[x, y];
		var data = TileObjectData.GetTileData(tile);
		if (data == null || (data.Width == 1 && data.Height == 1))
		{
			tile.Clear(Foreground);
			return;
		}

		var origin = TileObjectData.TopLeft(x, y);
		for (int dx = 0; dx < data.Width; dx++)
		{
			for (int dy = 0; dy < data.Height; dy++)
			{
				var part = Main.tile[origin.X + dx, origin.Y + dy];
				if (part.HasTile && part.TileType == type)
				{
					part.Clear(Foreground);
				}
			}
		}
	}

	/// <summary>
	/// 制造獠牙地形下半部分的一个盘状物
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	public static void BuildTuskArray(int x, int y)
	{
		for (int Dy = 0; Dy < 300; Dy++)
		{
			if (Main.tile[x, y + Dy].HasTile)
			{
				y += Dy + ArrayDepth;
				break;
			}
		}
		if (!CanClearSite(x, y))
		{
			return;
		}
		ClearSiteObjects(x, y);
		for (int i = -ArrayRadius; i <= ArrayRadius; i++)
		{
			for (int j = -ArrayRadius; j <= ArrayRadius; j++)
			{
				float Length = new Vector2(i, j).Length();
				var tile = TileUtils.SafeGetTile(x + i, y + j);
				if (Length is < ArrayRadius and > 18f)
				{
					if (tile.HasTile)
					{
						if (Main.tileSolid[tile.TileType])
						{
							tile.TileType = (ushort)ModContent.TileType<TuskFlesh>();
						}
						else
						{
							tile.ClearEverything();
						}
					}
					if (Length is < 24f and > 20f && j > -7)
					{
						tile.TileType = (ushort)ModContent.TileType<TuskFlesh>();
						tile.HasTile = true;
					}
				}
				if (Length < 19f)
				{
					if (tile.HasTile)
					{
						tile.HasTile = false;
					}
				}
				if (Length < 28f)
				{
					if (tile.WallType != WallID.None || (Length < 22f && j > -5))
					{
						tile.WallType = (ushort)ModContent.WallType<Walls.TuskFleshWall>();
					}
				}
			}
		}

		PlaceStone(x - 14, y, 1);
		PlaceStone(x - 6, y, 2);
		PlaceStone(x + 6, y, 3);
		PlaceStone(x + 14, y, 4);

		var tileWheel = Main.tile[x, y + 14];
		tileWheel.TileType = (ushort)ModContent.TileType<BloodyMossWheel>();
		tileWheel.HasTile = true;
	}

	/// <summary>
	/// 放置石碑
	/// </summary>
	/// <param name="x"></param>
	/// <param name="y"></param>
	/// <param name="stonetype"></param>
	public static void PlaceStone(int x, int y, int stonetype)
	{
		for (int j = 0; j < 71; j++)
		{
			var tile = Main.tile[x, y + j];
			if (tile.HasTile)
			{
				for (int dx = -2; dx < 3; dx++)
				{
					var tileUp = Main.tile[x + dx, y + j - 1];
					tileUp.HasTile = false;
					var tileDown = Main.tile[x + dx, y + j];
					tileDown.TileType = (ushort)ModContent.TileType<TuskFlesh>();
					tileDown.HasTile = true;
					tileDown.Slope = SlopeType.Solid;
					tileDown.IsHalfBlock = false;
				}
				switch (stonetype)
				{
					case 1:
						TileUtils.PlaceFrameImportantTiles(x, y + j - 7, 1, 7, ModContent.TileType<StrangeTuskStone1>());
						break;
					case 2:
						TileUtils.PlaceFrameImportantTiles(x, y + j - 7, 1, 7, ModContent.TileType<StrangeTuskStone2>());
						break;
					case 3:
						TileUtils.PlaceFrameImportantTiles(x, y + j - 7, 1, 7, ModContent.TileType<StrangeTuskStone3>());
						break;
					case 4:
						TileUtils.PlaceFrameImportantTiles(x, y + j - 7, 1, 7, ModContent.TileType<StrangeTuskStone4>());
						break;
				}
				break;
			}
		}
	}

	/// <summary>
	/// 判定被抽出来的点是否具备建造獠牙地形的条件
	/// </summary>
	/// <param name="position"></param>
	/// <returns></returns>
	public static bool CanPlaceTusk(Point position)
	{
		if (position.X < 20 || position.Y - 60 < 20)
		{
			return false;
		}

		if (position.X + 160 > Main.maxTilesX - 20 || position.Y + 80 > Main.maxTilesY - 20)
		{
			return false;
		}

		for (int x = 0; x < 161; x++)
		{
			for (int y = -60; y < 81; y++)
			{
				if (Main.tile[x + position.X, y + position.Y].HasTile)
				{
					return false;
				}
			}
		}
		return true;
	}

	/// <summary>
	/// 让獠牙地里面的物块执行ShapeTile
	/// </summary>
	/// <param name="a"></param>
	/// <param name="b"></param>
	/// <param name="width"></param>
	/// <param name="height"></param>
	private static void SmoothTuskTile(int a, int b, int width = 256, int height = 512)
	{
		for (int y = 0; y < width; y += 1)
		{
			for (int x = 0; x < height; x += 1)
			{
				if (Main.tile[x + a, y + b].TileType == (ushort)ModContent.TileType<TuskFlesh>())
				{
					Tile.SmoothSlope(x + a, y + b, false);
					WorldGen.TileFrame(x + a, y + b, true, false);
				}
				else
				{
					WorldGen.TileFrame(x + a, y + b, true, false);
				}
				WorldGen.SquareWallFrame(x + a, y + b, true);
			}
		}
	}
}
