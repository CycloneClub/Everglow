using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.LampWood;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest;
using Everglow.Yggdrasil.YggdrasilTown.Walls;
using Terraria.Utilities;

namespace Everglow.Yggdrasil.WorldGeneration;

public partial class YggdrasilTownGeneration
{
	private const int MaxPoolSize = 900;
	private const int FloorSearch = 64;
	private const int MaxDepth = 16;
	private static readonly Point[] Neighbors = [new(1, 0), new(0, 1), new(-1, 0), new(0, -1)];

	// Before the checked pools are filled, ordinary water can only be left over
	// from templates. Later terrain can also bury parts of the original sources.
	private static void ClearTownWater()
	{
		for (int y = TownTop; y < Main.maxTilesY; y++)
		{
			for (int x = 0; x < Main.maxTilesX; x++)
			{
				var tile = Main.tile[x, y];
				if (tile.LiquidAmount > 0 && (tile.LiquidType == LiquidID.Water || BlocksLiquid(tile)))
				{
					tile.LiquidAmount = 0;
				}
			}
		}
	}

	// WaterCheck rebuilds both queues for the entire map. During a live reset
	// this also settles pending liquid in layers that already exist.
	private static void SettleLiquids()
	{
		var random = WorldGen.genRand;
		bool generating = WorldGen.gen;
		bool quickSettle = Liquid.quickSettle;
		bool quickFall = Liquid.quickFall;
		try
		{
			// Use generation updates without consuming the next layer's random stream.
			WorldGen.gen = true;
			WorldGen._genRand = new UnifiedRandom(WorldGen._lastSeed);
			if (Liquid.curMaxLiquid == 0)
			{
				Liquid.ReInit();
			}

			// Let tML and ModLiquidLib handle the initial fall before queue updates.
			Liquid.QuickWater(0);
			Liquid.quickSettle = true;
			for (int scan = 0; scan < 8; scan++)
			{
				WorldGen.WaterCheck();
				if (Liquid.numLiquid == 0 && LiquidBuffer.numLiquidBuffer == 0)
				{
					return;
				}

				for (int tick = 0; tick < 10000 && (Liquid.numLiquid > 0 || LiquidBuffer.numLiquidBuffer > 0); tick++)
				{
					Liquid.UpdateLiquid();
				}
			}

			Ins.Logger.Warn("Yggdrasil Town reached the liquid settlement limit. Remaining liquid will update in game.");
		}
		finally
		{
			WorldGen._genRand = random;
			WorldGen.gen = generating;
			Liquid.quickSettle = quickSettle;
			Liquid.quickFall = quickFall;
		}
	}

	private static bool BlocksLiquid(Tile tile) =>
		tile.HasTile && !tile.IsActuated && Main.tileSolid[tile.TileType] && !Main.tileSolidTop[tile.TileType];

	private static bool IsSeal(Point p)
	{
		var tile = Main.tile[p.X, p.Y];
		return BlocksLiquid(tile) && tile.BlockType == BlockType.Solid;
	}

	private static void FillTownPools(List<Point> pillars, List<Point> mines)
	{
		// The inter-stratum passage is carved through the dome after Town finishes.
		int topRow = DomeBottom;
		var town = GetMineTownBounds();
		int wall = ModContent.WallType<StoneDragonScaleWoodWall_Unsafe>();
		int stone = ModContent.TileType<StoneScaleWood>();
		var mineFloor = FindMineWaterLimits();
		var basin = new List<Point>();
		var visited = new HashSet<Point>();
		foreach (var source in pillars)
		{
			Fill(source, mine: false);
		}

		foreach (var source in mines)
		{
			Fill(source, mine: true);
		}

		void Fill(Point source, bool mine)
		{
			if (source.Y < topRow || !WorldGen.InWorld(source.X, source.Y, 20) || (mine && !IsInTangledSubmine(source)))
			{
				return;
			}

			// Project a sample to the nearest pocket below it. Never start inside a floor.
			var bottom = source;
			while (bottom.Y < source.Y + MaxDepth && IsSeal(bottom))
			{
				bottom.Y++;
			}

			int top = bottom.Y;
			while (bottom.Y < source.Y + FloorSearch && bottom.Y < Main.maxTilesY - 21 && !IsSeal(bottom))
			{
				bottom.Y++;
			}

			if (bottom.Y == top || !IsSeal(bottom))
			{
				return;
			}

			// Test successively lower waterlines. A rejected trial writes no tiles.
			for (int y = Math.Max(top, bottom.Y - MaxDepth); y < bottom.Y; y++)
			{
				if (Main.tile[source.X, y].LiquidAmount != 0)
				{
					break;
				}

				if (!Collect(new Point(source.X, y), mine))
				{
					continue;
				}

				foreach (Point p in basin)
				{
					var tile = Main.tile[p.X, p.Y];
					tile.LiquidType = LiquidID.Water;
					tile.LiquidAmount = byte.MaxValue;
				}

				break;
			}
		}

		bool Collect(Point start, bool mine)
		{
			visited.Clear();
			basin.Clear();
			basin.Add(start);
			visited.Add(start);
			for (int i = 0; i < basin.Count; i++)
			{
				var p = basin[i];
				var tile = Main.tile[p.X, p.Y];
				if (town.Contains(p) || BlocksLiquid(tile) || tile.LiquidAmount != 0
					|| (mine ? p.Y < mineFloor[p.X] || !IsInTangledSubmine(p) : tile.WallType != wall))
				{
					return false;
				}

				foreach (var direction in Neighbors)
				{
					Point next = p + direction;
					if (next.Y < topRow || !WorldGen.InWorld(next.X, next.Y, 20) || next.Y - start.Y > MaxDepth)
					{
						return false;
					}

					var neighbor = Main.tile[next.X, next.Y];
					if (neighbor.LiquidAmount > 0)
					{
						return false;
					}

					// A pillar must have stone sides on every row and may not cover a forest floor.
					if (!mine && direction.Y == 1 && neighbor.HasTile && TileLoader.GetTile(neighbor.TileType) is DarkForestGrass or TwilightGrassBlock or DarkForestSoil or FemaleLampWood or TwilightTree)
					{
						return false;
					}

					if (IsSeal(next))
					{
						if (!mine && direction.Y == 0 && (neighbor.TileType != stone || neighbor.WallType != wall))
						{
							return false;
						}

						continue;
					}

					// Follow upward bends too, up to the proposed free surface.
					if (next.Y >= start.Y && visited.Add(next))
					{
						if (basin.Count >= MaxPoolSize)
						{
							return false;
						}

						basin.Add(next);
					}
				}
			}

			return true;
		}
	}

	// The mine is below the forest. One lower bound per column covers both
	// scene scan margins and tree roots without allocating a world-sized mask.
	private static int[] FindMineWaterLimits()
	{
		var bounds = GetMineBounds(Main.maxTilesX, Main.maxTilesY);
		var limits = new int[Main.maxTilesX];
		int halfWidth = Main.buffScanAreaWidth / 2;
		int halfHeight = Main.buffScanAreaHeight / 2;
		for (int x = 0; x < Math.Min(Main.maxTilesX, bounds.Right + halfWidth); x++)
		{
			for (int y = Math.Min(bounds.Bottom + halfHeight, Main.maxTilesY - 1); y >= bounds.Top - halfHeight; y--)
			{
				var tile = Main.tile[x, y];
				if (tile.HasTile && TileLoader.GetTile(tile.TileType) is DarkForestGrass or TwilightGrassBlock or FemaleLampWood or FemaleLampLeaves or TwilightTree)
				{
					for (int i = Math.Max(0, x - halfWidth); i <= Math.Min(Main.maxTilesX - 1, x + halfWidth); i++)
					{
						limits[i] = Math.Max(limits[i], y + halfHeight + 1);
					}

					break;
				}
			}
		}

		Exclude(TwilightRelicCenter, 400);
		foreach (var bubble in TwilightBubbles)
		{
			Exclude(bubble.Center, bubble.Radius);
		}

		return limits;

		void Exclude(Vector2 center, float radius)
		{
			for (int x = Math.Max(0, (int)(center.X - radius)); x <= Math.Min(Main.maxTilesX - 1, (int)(center.X + radius)); x++)
			{
				limits[x] = Math.Max(limits[x], (int)(center.Y + radius) + 1);
			}
		}
	}
}
