using System.Reflection;
using Everglow.Commons.Utilities;
using Everglow.Yggdrasil;
using Everglow.Yggdrasil.KelpCurtain.Tiles;
using Everglow.Yggdrasil.KelpCurtain.Tiles.GeyserAirBuds;
using Everglow.Yggdrasil.WorldGeneration;
using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Everglow.UnitTests.Modules.Yggdrasil;

[TestClass]
[DoNotParallelize]
public class LayerBarrierTests
{
	private const int Width = 1024;
	private const int Height = 800;
	private const int Boundary = 500;
	private const ushort GateType = TileID.GrayBrick;
	private const int GateX = 722;
	// 封印放在实际搜寻范围内，让隧道生成自行定位入口。
	private static readonly Point Seal = new(500, 712);
	private static readonly Point Entrance = Seal + new Point(250, 5);
	private readonly List<Action> restore = [];

	[TestInitialize]
	public void Initialize()
	{
		Program.SavePath = string.Empty;
		int width = Main.maxTilesX;
		int height = Main.maxTilesY;
		var random = WorldGen._genRand;
		var mainRandom = Main.rand;
		restore.Add(() =>
		{
			Main.maxTilesX = width;
			Main.maxTilesY = height;
			WorldGen._genRand = random;
			Main.rand = mainRandom;
		});
		Main.maxTilesX = Width;
		Main.maxTilesY = Height;
		Preserve<TileTypeData>();
		Preserve<WallTypeData>();
		Preserve<TileWallWireStateData>();
		Preserve<LiquidData>();
		Preserve<TileWallBrightnessInvisibilityData>();
		SetTile<KelpCurtainAccessGate>(GateType);
		SetTile<SquamousShellSeal>(TileID.ObsidianBrick);
		Main.tile[Seal.X, Seal.Y].ResetToType(TileID.ObsidianBrick);
		var system = typeof(ContentInstance<KelpCurtainGateSystem>).GetProperty(nameof(ContentInstance<KelpCurtainGateSystem>.Instance))!;
		var original = system.GetValue(null);
		restore.Add(() => system.SetValue(null, original));
		system.SetValue(null, new KelpCurtainGateSystem());
		PrepareGateWorld();
		SetTile<StoneScaleWood>(TileID.WoodBlock);
		SetTile<OldMoss>(TileID.Mud);
		SetTile<GeyserAirBudsPlatform>(TileID.Platforms);
		PrepareStoneCage();
	}

	private void PrepareGateWorld()
	{
		var world = typeof(SubworldSystem).GetField("current", BindingFlags.Static | BindingFlags.NonPublic)!;
		var previousWorld = world.GetValue(null);
		int mode = Main.netMode;
		bool generating = WorldGen.generatingWorld;
		bool downed = YggdrasilWorldSystem.DownedSquamousShell;
		restore.Add(() =>
		{
			world.SetValue(null, previousWorld);
			Main.netMode = mode;
			WorldGen.generatingWorld = generating;
			YggdrasilWorldSystem.DownedSquamousShell = downed;
		});
		world.SetValue(null, new YggdrasilWorld());
		YggdrasilWorldSystem.DownedSquamousShell = false;
		Main.netMode = NetmodeID.SinglePlayer;
		WorldGen.generatingWorld = false;
	}

	private static void PrepareStoneCage()
	{
		// 原石牢的直廊到入口左侧 6 格结束，之后是尚未开挖的岩层。
		for (int x = Entrance.X - 46; x <= Entrance.X + 120 + 58; x++)
		{
			for (int y = 0; y <= Entrance.Y + 52; y++)
			{
				Main.tile[x, y].ClearEverything();
				if (y >= Boundary && (x > Entrance.X - 6 || y < Entrance.Y || y >= Entrance.Y + 5))
				{
					Main.tile[x, y].ResetToType(TileID.WoodBlock);
				}
			}
		}
	}

	private void SetTile<T>(ushort type)
		where T : ModTile, new()
	{
		var instance = typeof(ContentInstance<T>).GetProperty(nameof(ContentInstance<T>.Instance))!;
		var original = instance.GetValue(null);
		restore.Add(() => instance.SetValue(null, original));
		var tile = new T();
		typeof(ModTile).GetProperty(nameof(ModTile.Type))!.SetValue(tile, type);
		instance.SetValue(null, tile);
	}

	private void Preserve<T>()
		where T : unmanaged, ITileData
	{
		var data = Main.tile.GetData<T>();
		var snapshot = new T[Width * Height];
		int stride = Main.tile.Height;
		for (int x = 0; x < Width; x++)
		{
			Array.Copy(data, x * stride, snapshot, x * Height, Height);
			Array.Clear(data, x * stride, Height);
		}
		restore.Add(() =>
		{
			for (int x = 0; x < Width; x++)
			{
				Array.Copy(snapshot, x * Height, data, x * stride, Height);
			}
		});
	}

	[TestCleanup]
	public void Cleanup()
	{
		foreach (var action in restore)
		{
			action();
		}
	}

	private static T Stage<T>(string name)
		where T : Delegate =>
		typeof(KelpCurtainGeneration).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)!.CreateDelegate<T>();

	[TestMethod]
	public void NoiseExtendsBothSidesIndependentlyAndSealsWorldEdges()
	{
		var noise = TileUtils.LargeSmokeTexturePixelG;
		int upper = noise[0, Boundary];
		int lower = noise[1, Boundary + 512];
		restore.Add(() =>
		{
			noise[0, Boundary] = upper;
			noise[1, Boundary + 512] = lower;
		});
		noise[0, Boundary] = 255;
		noise[1, Boundary + 512] = 255;
		BuildBarrier();
		Assert.IsTrue(Main.tile[0, Boundary - 16].HasTile);
		Assert.IsFalse(Main.tile[0, Boundary + 16].HasTile);
		Assert.IsTrue(Main.tile[1, Boundary + 16].HasTile);
		Assert.IsFalse(Main.tile[1, Boundary - 16].HasTile);
		for (int x = 0; x < Width; x++)
		{
			if (Math.Abs(x - (Entrance.X + 120)) < 58)
			{
				continue;
			}
			for (int y = Boundary - 8; y <= Boundary + 8; y++)
			{
				var tile = Main.tile[x, y];
				Assert.IsTrue(tile.HasTile && tile.TileType == TileID.Stone);
			}
		}
	}

	private static void BuildBarrier() =>
		Stage<Action<Point, int, ushort, ushort>>("BuildLayer1To2Boundary")(Entrance, Boundary, TileID.Stone, TileID.WoodBlock);

	[TestMethod]
	public void NoiseFollowsBothBendsAndTheFloorStaysLevel()
	{
		int left = Entrance.X + 120 - 58;
		int right = Entrance.X + 120 + 58;
		int roof = Entrance.Y - 33;
		int floor = Entrance.Y + 52;
		var noise = TileUtils.LargeSmokeTexturePixelG;
		void Peak(int sample, int row)
		{
			int x = (int)(Math.Abs(sample) * 1.3) % noise.GetLength(0);
			int old = noise[x, row];
			restore.Add(() => noise[x, row] = old);
			noise[x, row] = 255;
		}

		Peak(left, Boundary);
		Peak(left + 40, Boundary);
		Peak(left + (roof - Boundary) + 34, Boundary);
		Peak(right - 60, Boundary + 512);
		Peak(right - (floor - Boundary) - 70, Boundary + 512);
		BuildBarrier();

		static bool IsRock(int x, int y) => Main.tile[x, y].HasTile && Main.tile[x, y].TileType == TileID.Stone;
		// 分界线、外弯圆弧和竖井起点共用同一厚度采样。
		Assert.IsTrue(IsRock(left, Boundary - 16));
		Assert.IsTrue(IsRock(left + 11, Boundary - 11));
		Assert.IsTrue(IsRock(left + 16, Boundary));
		Assert.IsTrue(IsRock(left + 16, Boundary + 40));
		Assert.IsTrue(IsRock(left - 34, roof + 16));
		Assert.IsTrue(IsRock(right + 16, Boundary + 60));
		Assert.IsTrue(IsRock(right - 70, floor + 16));
		Assert.IsFalse(IsRock(right - 69, floor + 16));
		for (int x = GateX + 3; x <= right; x++)
		{
			Assert.IsTrue(IsRock(x, floor), $"Missing floor at {x}.");
			if (x < right - 20)
			{
				Assert.IsFalse(IsRock(x, Entrance.Y + 17), $"Unexpected ledge at {x}.");
			}
		}
	}

	private static List<Point> BlackRockTiles()
	{
		List<Point> rocks = [];
		for (int x = 0; x < Width; x++)
		{
			for (int y = 0; y < Height; y++)
			{
				var tile = Main.tile[x, y];
				if (tile.HasTile && tile.TileType == TileID.Stone)
				{
					rocks.Add(new Point(x, y));
				}
			}
		}
		return rocks;
	}

	[TestMethod]
	[DataRow(42, 0)]
	[DataRow(107, 255)]
	[DataRow(2026, -1)]
	public void OnlyTheDoorwayConnectsTheTwoLayers(int seed, int noiseValue)
	{
		WorldGen._genRand = new UnifiedRandom(seed);
		var noise = new Random(seed);
		foreach (var channel in new[] { TileUtils.LargeSmokeTexturePixelR, TileUtils.LargeSmokeTexturePixelG })
		{
			foreach (int row in new[] { Boundary, Boundary + 512 })
			{
				int[] saved = new int[channel.GetLength(0)];
				for (int x = 0; x < saved.Length; x++)
				{
					saved[x] = channel[x, row];
					channel[x, row] = noiseValue < 0 ? noise.Next(256) : noiseValue;
				}
				restore.Add(() =>
				{
					for (int x = 0; x < saved.Length; x++)
					{
						channel[x, row] = saved[x];
					}
				});
			}
		}
		var entrance = Entrance;
		BuildBarrier();
		var originalRock = BlackRockTiles();
		Main.rand = new UnifiedRandom(seed);
		KelpCurtainGeneration.BuildTunnelTo2ndStratum();
		CollectionAssert.AreEqual(originalRock, BlackRockTiles(), "The tunnel must not cut or patch the prebuilt barrier.");
		AssertShaftCover(entrance);
		// 模拟宝库侵入上半层，所有非黑岩地形均可挖通。
		for (int x = 0; x < entrance.X; x++)
		{
			for (int y = Boundary - 22; y <= Boundary; y++)
			{
				var tile = Main.tile[x, y];
				tile.HasTile = false;
			}
		}
		AssertGateControlsPassage(entrance);
	}

	private static void AssertGateControlsPassage(Point entrance)
	{
		Assert.IsFalse(CanReachUpperLayer(entrance, digLining: true));
		AdvanceGate(1);
		Assert.IsFalse(Main.tile[GateX, entrance.Y].IsActuated);
		YggdrasilWorldSystem.DownedSquamousShell = true;
		AdvanceGate(1);
		Assert.IsTrue(CanReachUpperLayer(entrance, digLining: false));
		AdvanceGate(600);
		Assert.IsTrue(CanReachUpperLayer(entrance, digLining: false));
	}

	private static void AdvanceGate(int ticks)
	{
		var system = ModContent.GetInstance<KelpCurtainGateSystem>();
		for (int tick = 0; tick < ticks; tick++)
		{
			system.PostUpdateWorld();
		}
	}

	[TestMethod]
	public void KelpCurtainGateIsCenteredInFlatFiveTileWall()
	{
		BuildBarrier();
		for (int x = GateX - 3; x <= GateX + 5; x++)
		{
			int material = Math.Abs(x - GateX) <= 2 ? TileID.Stone : TileID.WoodBlock;
			var top = Main.tile[x, Entrance.Y - 1];
			var bottom = Main.tile[x, Entrance.Y + 5];
			Assert.IsTrue(top.HasTile && top.TileType == material);
			Assert.IsTrue(bottom.HasTile && bottom.TileType == material);
			for (int row = 0; row < 5; row++)
			{
				var tile = Main.tile[x, Entrance.Y + row];
				Assert.AreEqual(x == GateX, tile.HasTile);
				if (x == GateX)
				{
					Assert.AreEqual(GateType, tile.TileType);
					Assert.AreEqual((short)(18 * row), tile.TileFrameY);
				}
			}
		}
	}

	[TestMethod]
	public void GateAvoidsUnevenFloorInsteadOfLevelingIt()
	{
		var dip = Main.tile[GateX, Entrance.Y + 5];
		dip.ClearTile();
		var edge = Main.tile[GateX - 1, Entrance.Y + 5];
		edge.IsHalfBlock = true;
		BuildBarrier();
		Assert.IsFalse(dip.HasTile);
		Assert.IsTrue(edge.IsHalfBlock);
		Assert.AreEqual(GateType, Main.tile[GateX + 3, Entrance.Y].TileType);
		YggdrasilWorldSystem.DownedSquamousShell = true;
		AdvanceGate(1);
		Assert.IsTrue(Main.tile[GateX + 3, Entrance.Y].IsActuated);
	}

	[TestMethod]
	public void DistantFloorGapDoesNotMoveGateFromCenter()
	{
		var gap = Main.tile[GateX + 6, Entrance.Y + 5];
		gap.ClearTile();
		BuildBarrier();
		Assert.IsFalse(gap.HasTile);
		Assert.AreEqual(GateType, Main.tile[GateX, Entrance.Y].TileType);
	}

	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void GateRestsOnActualFloorIfStoneCageIsOneRowDeeper(bool lowerCeiling)
	{
		for (int x = Entrance.X - 46; x <= Entrance.X - 6; x++)
		{
			Main.tile[x, Entrance.Y + 5].ClearTile();
			if (lowerCeiling)
			{
				Main.tile[x, Entrance.Y].ResetToType(TileID.WoodBlock);
			}
		}
		BuildBarrier();
		Assert.AreEqual(TileID.Stone, Main.tile[GateX, Entrance.Y].TileType);
		Assert.AreEqual(GateType, Main.tile[GateX, Entrance.Y + 1].TileType);
		Assert.AreEqual(GateType, Main.tile[GateX, Entrance.Y + 5].TileType);
		Assert.AreEqual(TileID.Stone, Main.tile[GateX, Entrance.Y + 6].TileType);
		Assert.AreEqual(lowerCeiling, Main.tile[GateX + 3, Entrance.Y].HasTile);
		Assert.IsFalse(Main.tile[GateX + 3, Entrance.Y + 5].HasTile);
		Assert.IsFalse(Main.tile[GateX - 3, Entrance.Y + 5].HasTile);
		YggdrasilWorldSystem.DownedSquamousShell = true;
		AdvanceGate(1);
		Assert.IsTrue(Main.tile[GateX, Entrance.Y + 5].IsActuated);
	}

	[TestMethod]
	public void FogFillsTheBlackRockChamberIndependentlyOfCollision()
	{
		BuildBarrier();
		var top = new Point(GateX, Entrance.Y);
		var getBounds = typeof(KelpCurtainAccessGate_VFX).GetMethod("GetPassageFogBounds", BindingFlags.NonPublic | BindingFlags.Static)!
			.CreateDelegate<Func<Point, Point, Rectangle>>();
		var fog = getBounds(top, Entrance);
		Assert.AreEqual((GateX + 1) * 16, fog.Left);
		Assert.AreEqual((Entrance.X + 120 + 58 - 8) * 16, fog.Right);
		Assert.AreEqual((Entrance.Y - 33 + 8) * 16, fog.Top);
		Assert.AreEqual((Entrance.Y + 52 - 8) * 16, fog.Bottom);
		Assert.IsTrue(fog.Contains((Entrance.X + 120) * 16, Entrance.Y * 16));
		Assert.IsFalse(Main.tile[GateX + 4, Entrance.Y].HasTile);
		Assert.IsFalse(Main.tile[GateX + 5, Entrance.Y].HasTile);
		Assert.IsNull(typeof(KelpCurtainAccessGate).GetMethod("MouseOver", BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.Instance));
	}

	private static Func<Point, Rectangle, bool, KelpCurtainAccessGate_VFX?> FogUpdate() =>
		typeof(KelpCurtainGateSystem).GetMethod("UpdateFog", BindingFlags.NonPublic | BindingFlags.Instance)!
			.CreateDelegate<Func<Point, Rectangle, bool, KelpCurtainAccessGate_VFX?>>(ModContent.GetInstance<KelpCurtainGateSystem>());

	[TestMethod]
	public void FogFadesOnDefeatAndStaysGoneWhenReentering()
	{
		BuildBarrier();
		var update = FogUpdate();
		var view = new Rectangle(GateX * 16, Entrance.Y * 16, 800, 450);
		var fog = update(Entrance, view, false);
		Assert.IsNotNull(fog);
		for (int tick = 1; tick <= 24; tick++)
		{
			Assert.IsNull(update(Entrance, view, true));
			Assert.AreEqual(tick < 24, fog.Active);
		}
		Assert.IsNull(update(Entrance, Rectangle.Empty, true));
		Assert.IsNull(update(Entrance, view, true));
	}

	[TestMethod]
	[DataRow(-1)]
	[DataRow(1)]
	public void OnlyTheAdjacentColumnIsProtectedWhileLocked(int side)
	{
		BuildBarrier();
		var guard = new KelpCurtainGateProtection();
		int x = GateX + side;
		bool damaged = false;
		for (int row = -1; row <= 5; row++)
		{
			int y = Entrance.Y + row;
			bool outside = row is < 0 or >= 5;
			Assert.AreEqual(outside, guard.CanPlace(x, y, TileID.Platforms));
			Assert.AreEqual(outside, guard.CanKillTile(x, y, TileID.Stone, ref damaged));
			Assert.AreEqual(outside, guard.CanExplode(x, y, TileID.Stone));
			Assert.IsTrue(guard.CanPlace(x + side, y, TileID.Platforms));
			Assert.IsTrue(guard.CanKillTile(x + side, y, TileID.Stone, ref damaged));
		}
		WorldGen.generatingWorld = true;
		Assert.IsTrue(guard.CanPlace(x, Entrance.Y, TileID.Platforms));
		WorldGen.generatingWorld = false;
		YggdrasilWorldSystem.DownedSquamousShell = true;
		AdvanceGate(1);
		Assert.IsTrue(guard.CanPlace(x, Entrance.Y, TileID.Platforms));
		Assert.IsTrue(guard.CanKillTile(x, Entrance.Y, TileID.Stone, ref damaged));
	}

	[TestMethod]
	public void DefeatOpensAllFiveRowsWithoutChangingFramesOrAdjacentTiles()
	{
		BuildBarrier();
		Main.tile[GateX + 1, Entrance.Y + 2].ResetToType(TileID.WoodBlock);
		AdvanceGate(1);
		Assert.IsFalse(Main.tile[GateX, Entrance.Y].IsActuated);
		YggdrasilWorldSystem.DownedSquamousShell = true;
		AdvanceGate(1);
		for (int row = 0; row < 5; row++)
		{
			var tile = Main.tile[GateX, Entrance.Y + row];
			Assert.IsTrue(tile.HasTile && tile.IsActuated);
			Assert.AreEqual(GateType, tile.TileType);
			Assert.AreEqual((short)(row * 18), tile.TileFrameY);
		}
		var adjacent = Main.tile[GateX + 1, Entrance.Y + 2];
		Assert.IsTrue(adjacent.HasTile && !adjacent.IsActuated);
		Assert.AreEqual(TileID.WoodBlock, adjacent.TileType);
	}

	[TestMethod]
	public void AlreadyDefeatedWorldKeepsItsGateOpenWithoutInteraction()
	{
		YggdrasilWorldSystem.DownedSquamousShell = true;
		BuildBarrier();
		Assert.IsFalse(Main.tile[GateX + 3, Entrance.Y].HasTile);
		AdvanceGate(1);
		var gate = ModContent.GetInstance<KelpCurtainAccessGate>();
		Assert.IsFalse(gate.RightClick(GateX, Entrance.Y));
		AdvanceGate(600);
		for (int row = 0; row < 5; row++)
		{
			Assert.IsTrue(Main.tile[GateX, Entrance.Y + row].IsActuated);
		}
	}

	[TestMethod]
	public void DedicatedServerSkipsGateVisuals()
	{
		BuildBarrier();
		bool wasDedicated = Main.dedServ;
		restore.Add(() => Main.dedServ = wasDedicated);
		Main.dedServ = true;
		Main.netMode = NetmodeID.Server;
		ModContent.GetInstance<KelpCurtainGateSystem>().PreUpdateDusts();
		Assert.IsFalse(Main.tile[GateX, Entrance.Y].IsActuated);
	}

	[TestMethod]
	public void ShaftViewCreatesOneFogWithoutSeeingTheGate()
	{
		BuildBarrier();
		var update = FogUpdate();
		var shaft = new Rectangle((Entrance.X + 105) * 16, (Entrance.Y - 10) * 16, 640, 360);
		var door = new Rectangle(GateX * 16, Entrance.Y * 16, 640, 360);
		Assert.IsTrue(shaft.Left > GateX * 16 + 800);
		Assert.IsNull(update(Entrance, Rectangle.Empty, false));
		var first = update(Entrance, shaft, false);
		Assert.IsNotNull(first);
		Assert.IsNull(update(Entrance, door, false));
		Assert.IsTrue(first.Active);
		Assert.IsNull(update(Entrance, Rectangle.Empty, false));
		Assert.IsFalse(first.Active);
		var second = update(Entrance, shaft, false);
		Assert.IsNotNull(second);
		Assert.AreNotSame(first, second);
		ModContent.GetInstance<KelpCurtainGateSystem>().ClearWorld();
		Assert.IsFalse(second.Active);
	}

	[TestMethod]
	public void OnlyLockedMiddleFrameDrawsTheEmblem()
	{
		BuildBarrier();
		var gate = ModContent.GetInstance<KelpCurtainAccessGate>();
		for (int row = 0; row < 5; row++)
		{
			int y = Entrance.Y + row;
			var tile = Main.tile[GateX, y];
			short frameX = tile.TileFrameX;
			short frameY = tile.TileFrameY;
			int width = 16;
			int height = 16;
			int offset = 0;
			gate.SetDrawPositions(GateX, y, ref width, ref offset, ref height, ref frameX, ref frameY);
			Assert.AreEqual(row * 16, (int)frameY);
			Assert.AreEqual(row * 18, (int)tile.TileFrameY);
			var data = new Terraria.DataStructures.TileDrawInfo { tileCache = tile };
			gate.DrawEffects(GateX, y, null!, ref data);
			Assert.AreEqual(row == 2 ? new Rectangle(18, 0, 16, 16) : Rectangle.Empty, data.glowSourceRect);
		}
		YggdrasilWorldSystem.DownedSquamousShell = true;
		var unlocked = new Terraria.DataStructures.TileDrawInfo { tileCache = Main.tile[GateX, Entrance.Y + 2] };
		gate.DrawEffects(GateX, Entrance.Y + 2, null!, ref unlocked);
		Assert.AreEqual(Rectangle.Empty, unlocked.glowSourceRect);
	}

	[TestMethod]
	public void ClientFogUpdateDoesNotOpenGateOnDefeat()
	{
		BuildBarrier();
		Main.netMode = NetmodeID.MultiplayerClient;
		YggdrasilWorldSystem.DownedSquamousShell = true;
		ModContent.GetInstance<KelpCurtainGateSystem>().PreUpdateDusts();
		Assert.IsFalse(Main.tile[GateX, Entrance.Y].IsActuated);
	}

	[TestMethod]
	public void OpenGateDarkensWithoutHidingTheDoor()
	{
		BuildBarrier();
		var gate = ModContent.GetInstance<KelpCurtainAccessGate>();
		var light = new Color(200, 100, 50);
		var data = new Terraria.DataStructures.TileDrawInfo
		{
			tileCache = Main.tile[GateX, Entrance.Y],
			tileLight = light,
			finalColor = light,
		};
		gate.DrawEffects(GateX, Entrance.Y, null!, ref data);
		Assert.AreEqual(light, data.finalColor);
		YggdrasilWorldSystem.DownedSquamousShell = true;
		AdvanceGate(1);
		Assert.IsTrue(gate.PreDraw(GateX, Entrance.Y, null!));
		gate.DrawEffects(GateX, Entrance.Y, null!, ref data);
		Assert.AreEqual(140, (int)data.finalColor.R, 1);
		Assert.AreEqual(70, (int)data.finalColor.G, 1);
		Assert.AreEqual(35, (int)data.finalColor.B, 1);
		Assert.AreEqual(255, (int)data.finalColor.A);
	}

	[TestMethod]
	[DataRow(35)]
	[DataRow(42)]
	[DataRow(107)]
	[DataRow(2026)]
	public void OriginalTunnelProfileIsPreserved(int seed)
	{
		WorldGen._genRand = new UnifiedRandom(seed);
		Main.rand = new UnifiedRandom(seed);
		KelpCurtainGeneration.BuildTunnelTo2ndStratum();
		var expected = new List<ushort>();
		for (int x = Entrance.X - 9; x < Entrance.X + 90; x++)
		{
			for (int y = Entrance.Y - 8; y <= Entrance.Y + 10; y++)
			{
				var tile = Main.tile[x, y];
				expected.Add(tile.HasTile ? tile.TileType : (ushort)0);
			}
		}

		PrepareStoneCage();
		WorldGen._genRand = new UnifiedRandom(seed);
		Main.rand = new UnifiedRandom(seed);
		BuildBarrier();
		KelpCurtainGeneration.BuildTunnelTo2ndStratum();
		int index = 0;
		for (int x = Entrance.X - 9; x < Entrance.X + 90; x++)
		{
			for (int y = Entrance.Y - 8; y <= Entrance.Y + 10; y++)
			{
				var tile = Main.tile[x, y];
				Assert.AreEqual(expected[index++], tile.HasTile ? tile.TileType : (ushort)0, $"Changed passage at ({x}, {y}).");
			}
		}
		Assert.IsFalse(Main.tile[Entrance.X, Entrance.Y - 4].HasTile);
		AssertGateControlsPassage(Entrance);
	}

	private static void AssertShaftCover(Point entrance)
	{
		int shaftX = entrance.X + 120;
		for (int y = Boundary - 20; y <= entrance.Y + 72; y++)
		{
			for (int x = shaftX - 78; x <= shaftX + 78; x++)
			{
				var tile = Main.tile[x, y];
				if (tile.HasTile && tile.TileType == TileID.Stone)
				{
					Assert.IsTrue(YggdrasilWorldGeneration.EmbeddingDepth(x, y) > 3, $"Exposed black rock at ({x}, {y}).");
				}
			}
		}

		// 两侧井壁和井底都必须有实体覆层，且覆层后仍是黑岩。
		CheckFace(1, 0);
		CheckFace(-1, 0);
		CheckFace(0, 1);

		void CheckFace(int dx, int dy)
		{
			int x = shaftX;
			int y = dy == 0 ? Boundary + 60 : entrance.Y;
			// 从黑岩中心向井内量，避开井里的平台和石笋。
			int offset = dy == 0 ? 58 : 52;
			while (offset > 0)
			{
				var tile = Main.tile[x + dx * offset, y + dy * offset];
				if (!tile.HasTile || tile.TileType != TileID.Stone)
				{
					break;
				}
				offset--;
			}
			Assert.IsTrue(offset > 3 && offset < (dy == 0 ? 58 : 52));
			for (int i = 0; i < 4; i++)
			{
				var tile = Main.tile[x + dx * (offset - i), y + dy * (offset - i)];
				Assert.IsTrue(tile.HasTile && tile.TileType == TileID.WoodBlock);
			}
		}
	}

	private static bool CanReachUpperLayer(Point entrance, bool digLining)
	{
		var seen = new bool[Width, Height];
		var queue = new Queue<Point>();
		queue.Enqueue(entrance + new Point(-46, 2));
		while (queue.TryDequeue(out var point))
		{
			int x = point.X;
			int y = point.Y;
			if (x < 0 || x >= Width || y >= Height || seen[x, y])
			{
				continue;
			}
			var tile = Main.tile[x, y];
			if (tile.HasTile && !tile.IsActuated && !(digLining && tile.TileType == TileID.WoodBlock))
			{
				continue;
			}
			if (y == 0)
			{
				return true;
			}
			seen[x, y] = true;
			queue.Enqueue(new Point(x + 1, y));
			queue.Enqueue(new Point(x - 1, y));
			queue.Enqueue(new Point(x, y + 1));
			queue.Enqueue(new Point(x, y - 1));
		}
		return false;
	}
}
