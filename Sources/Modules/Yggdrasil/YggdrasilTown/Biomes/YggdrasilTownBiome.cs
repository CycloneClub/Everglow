using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Yggdrasil.YggdrasilTown.Background;
using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.FurnaceTiles;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest;
using SubworldLibrary;

namespace Everglow.Yggdrasil.YggdrasilTown.Biomes;

public class YggdrasilTownBiome : ModBiome
{
	public override int Music => GetMusic();

	public int GetMusic()
	{
		if (Mod != null)
		{
			if (YggdrasilTownCentralSystem.InArena_YggdrasilTown())
			{
				return MusicLoader.GetMusicSlot(Mod, ModAsset.Arena_BGM_Path);
			}
			return YggdrasilTownCentralSystem.InFurnace_YggdrasilTown()
				? MusicLoader.GetMusicSlot(Mod, ModAsset.FurnaceArea_BGM_Path)
				: !Main.dayTime ? MusicLoader.GetMusicSlot(Mod, ModAsset.NewYggdrasilTownBGM_Path) : MusicLoader.GetMusicSlot(Mod, ModAsset.YggdrasilTownBGM_Path);
		}
		else
		{
			return 0;
		}
	}

	public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

	public override string BestiaryIcon => ModAsset.YggdrasilTownIcon_Mod;

	public override string BackgroundPath => ModAsset.YggdrasilTown_MapBackground_Mod;

	public override string MapBackground => ModAsset.YggdrasilTown_MapBackground_Mod;

	public override ModWaterStyle WaterStyle => ModContent.GetInstance<Water.YggdrasilTownWaterStyle>();

	public override Color? BackgroundColor => base.BackgroundColor;

	public override void Load()
	{
		base.Load();
	}

	public override bool IsBiomeActive(Player player)
	{
		if (YggdrasilTownCentralSystem.InCanteen_YggdrasilTown())
		{
			return true;
		}
		if (YggdrasilTownCentralSystem.InUnion_YggdrasilTown())
		{
			return true;
		}
		if (YggdrasilTownCentralSystem.InPlayerRoom_YggdrasilTown())
		{
			return true;
		}
		return YggdrasilTownCentralSystem.InArena_YggdrasilTown() ? true : IsTownLayer(player.Center);
	}

	public static bool CheckedBiomeCenter = false;

	public static Vector2 BiomeCenter = Vector2.zeroVector;

	/// <summary>
	/// 地形中心
	/// </summary>
	public static Vector2 GetBiomeCenter()
	{
		if (!SubworldSystem.IsActive<YggdrasilWorld>())
		{
			CheckedBiomeCenter = false;
			return Vector2.Zero;
		}
		if (CheckedBiomeCenter)
		{
			return BiomeCenter;
		}

		CheckedBiomeCenter = true;
		int marker = ModContent.TileType<YggdrasilCommandBlock>();
		for (int x = 20; x < Main.maxTilesX - 20; x++)
		{
			for (int y = Math.Max(20, Main.maxTilesY - 2000); y < Main.maxTilesY - 20; y++)
			{
				Tile tile = TileUtils.SafeGetTile(x, y);
				if (tile.HasTile && tile.TileType == marker && tile.TileFrameX == 0 && tile.TileFrameY == 0)
				{
					BiomeCenter = new Point(x, y).ToWorldCoordinates();
					return BiomeCenter;
				}
			}
		}
		// 沿用现有地图在缺少命令方块时使用的默认中心。
		BiomeCenter = new Vector2(487, 20711).ToWorldCoordinates();
		return BiomeCenter;
	}

	public override void Unload()
	{
		CheckedBiomeCenter = false;
		BiomeCenter = Vector2.Zero;
	}

	/// <summary>按世界坐标判定天穹镇地层，供玩家群落和自然刷怪共用。</summary>
	public static bool IsTownLayer(Vector2 position)
	{
		if (!YggdrasilWorld.InYggdrasil)
		{
			return false;
		}
		if (BiomeCenter == Vector2.Zero)
		{
			BiomeCenter = GetBiomeCenter();
		}
		return BiomeCenter != Vector2.Zero && position.Y > BiomeCenter.Y - 18000;
	}

	public override void OnInBiome(Player player)
	{
		if (Main.maxRaining > 0)
		{
			Main.maxRaining = 0;
			Main.StopRain();
			Main.raining = false;
		}
		if (Main.slimeRain)
		{
			Main.StopSlimeRain();
		}
		Main.bloodMoon = false;

		if (!Main.dedServ)
		{
			AddBackground(ModContent.GetInstance<BackgroundSystem>());
		}
	}

	private static void AddBackground(BackgroundSystem bgSystem)
	{
		var screenCenter = Main.screenPosition + new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
		if (IsTownLayer(screenCenter))
		{
			bgSystem.AddBackgroundSlide(new YggdrasilTownBackgroundSky { WorldAnchor = BiomeCenter });
		}
		bool inYggdrasil = YggdrasilWorld.InYggdrasil;
		if (inYggdrasil && GreenRelicCentralWall.IsCameraInRange())
		{
			bgSystem.AddBackgroundSlide(new GreenRelicCentralWall());
		}
		else if (YggdrasilTownCentralSystem.InYggdrasilTown(screenCenter))
		{
			if (!bgSystem.HasBgSlide(typeof(Town_Close).FullName))
			{
				Town_Sky town_Sky = new Town_Sky();
				town_Sky.WorldAnchor = BiomeCenter;
				bgSystem.AddBackgroundSlide(town_Sky);

				Town_Far town_Far = new Town_Far();
				town_Far.WorldAnchor = BiomeCenter;
				bgSystem.AddBackgroundSlide(town_Far);

				Town_Middle town_Middle = new Town_Middle();
				town_Middle.WorldAnchor = BiomeCenter + new Vector2(0, -500);
				bgSystem.AddBackgroundSlide(town_Middle);

				Town_Close town_Close = new Town_Close();
				town_Close.WorldAnchor = BiomeCenter + new Vector2(0, -900);
				bgSystem.AddBackgroundSlide(town_Close);
			}
			if (inYggdrasil)
			{
				Point tileAnchor = BiomeCenter.ToTileCoordinates();
				var anchor = TileUtils.SafeGetTile(tileAnchor);
				if (anchor.HasTile && anchor.TileType == ModContent.TileType<YggdrasilCommandBlock>())
				{
					var areaOrigin = BiomeCenter + new Vector2(228, -464);
					AddTownBackgrounds(bgSystem, areaOrigin);
				}
			}
		}
	}

	private static void AddTownBackgrounds(BackgroundSystem bgSystem, Vector2 centerPosWorld)
	{
		if (bgSystem.HasBgSlide(typeof(YggdrasilTown_Construct).FullName))
		{
			return;
		}

		List<Vector2> polygon = new List<Vector2>();
		polygon.Add(centerPosWorld + new Vector2(-210, 0) * 16);
		polygon.Add(centerPosWorld + new Vector2(-210, -30) * 16);
		polygon.Add(centerPosWorld + new Vector2(-150, -60) * 16);
		polygon.Add(centerPosWorld + new Vector2(-50, -89) * 16);
		polygon.Add(centerPosWorld + new Vector2(-20, -89) * 16);
		polygon.Add(centerPosWorld + new Vector2(60, -50) * 16);
		polygon.Add(centerPosWorld + new Vector2(120, -65) * 16);
		polygon.Add(centerPosWorld + new Vector2(170, -60) * 16);
		polygon.Add(centerPosWorld + new Vector2(210, -20) * 16);
		polygon.Add(centerPosWorld + new Vector2(210, 0) * 16);
		List<Point> bgArea = TileUtils.GetPolygonAreaOfTilePos(polygon);

		YggdrasilTown_Construct ytc = new YggdrasilTown_Construct();
		ytc.WorldAnchor = centerPosWorld + new Vector2(32, 704);
		ytc.TileAnchor = centerPosWorld.ToTileCoordinates() + new Point(-14, 29);
		ytc.BgTiles = bgArea;
		bgSystem.AddBackgroundSlide(ytc);

		GiantFurnace_Construct gfc = new GiantFurnace_Construct();
		gfc.WorldAnchor = centerPosWorld + new Vector2(183, 63) * 16 + new Vector2(4, 24);
		gfc.BgTiles = TileUtils.GetAABBAreaOfTile((int)centerPosWorld.X / 16 + 134, (int)centerPosWorld.Y / 16 + 32, 92, 60);
		gfc.TileAnchor = centerPosWorld.ToTileCoordinates() + new Point(-14, 29);
		bgSystem.AddBackgroundSlide(gfc);

		GiantFurnace_Construct_Far gfcf = new GiantFurnace_Construct_Far();
		gfcf.WorldAnchor = centerPosWorld + new Vector2(183, 63) * 16 + new Vector2(-264, -164);
		gfcf.BgTiles = TileUtils.GetAABBAreaOfTile((int)centerPosWorld.X / 16 + 106, (int)centerPosWorld.Y / 16 + 34, 112, 60);
		gfcf.TileAnchor = centerPosWorld.ToTileCoordinates() + new Point(-14, 29);
		bgSystem.AddBackgroundSlide(gfcf);

		GiantFurnace_Construct_Sky gfcs = new GiantFurnace_Construct_Sky();
		gfcs.WorldAnchor = centerPosWorld + new Vector2(0, -240);
		gfcs.BgTiles = TileUtils.GetAABBAreaOfTile((int)centerPosWorld.X / 16 + 106, (int)centerPosWorld.Y / 16 + 4, 112, 90);
		gfcs.TileAnchor = centerPosWorld.ToTileCoordinates() + new Point(-14, 29);
		bgSystem.AddBackgroundSlide(gfcs);

		FurnaceScoreShop fSS = new FurnaceScoreShop();
		fSS.WorldAnchor = centerPosWorld + new Vector2(-124, 920);
		fSS.BgTiles = TileUtils.GetAABBAreaOfTile((int)centerPosWorld.X / 16 + 102, (int)centerPosWorld.Y / 16 + 78, 20, 14);
		fSS.TileAnchor = centerPosWorld.ToTileCoordinates() + new Point(-14, 29);
		bgSystem.AddBackgroundSlide(fSS);
	}
}
