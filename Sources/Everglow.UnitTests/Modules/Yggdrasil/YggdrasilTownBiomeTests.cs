using System.Reflection;
using System.Runtime.CompilerServices;
using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Yggdrasil;
using Everglow.Yggdrasil.Common.NPCSpawn;
using Everglow.Yggdrasil.KelpCurtain;
using Everglow.Yggdrasil.YggdrasilTown.Background;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ID;

namespace Everglow.UnitTests.Modules.Yggdrasil;

[TestClass]
[DoNotParallelize]
public class YggdrasilTownBiomeTests
{
	private const int BoundaryY = 18900 * 16;
	private static readonly FieldInfo CurrentWorld = typeof(SubworldSystem).GetField("current", BindingFlags.Static | BindingFlags.NonPublic)!;
	private object? oldWorld;
	private Vector2 oldCenter;
	private Vector2 oldScreenPosition;
	private bool oldCheckedCenter;
	private bool oldDedServ;
	private int oldMode;
	private int oldHeight;

	[TestInitialize]
	public void Initialize()
	{
		Program.SavePath = string.Empty;
		oldWorld = CurrentWorld.GetValue(null);
		oldCenter = YggdrasilTownBiome.BiomeCenter;
		oldCheckedCenter = YggdrasilTownBiome.CheckedBiomeCenter;
		oldScreenPosition = Main.screenPosition;
		oldDedServ = Main.dedServ;
		oldMode = Main.netMode;
		oldHeight = Main.maxTilesY;
		var world = new YggdrasilWorld();
		CurrentWorld.SetValue(null, world);
		Main.maxTilesY = world.Height;
		YggdrasilTownBiome.BiomeCenter = new Point(487, 20591).ToWorldCoordinates();
		YggdrasilTownBiome.CheckedBiomeCenter = true;
	}

	[TestCleanup]
	public void Cleanup()
	{
		CurrentWorld.SetValue(null, oldWorld);
		YggdrasilTownBiome.BiomeCenter = oldCenter;
		YggdrasilTownBiome.CheckedBiomeCenter = oldCheckedCenter;
		Main.screenPosition = oldScreenPosition;
		Main.dedServ = oldDedServ;
		Main.netMode = oldMode;
		Main.maxTilesY = oldHeight;
	}

	[TestMethod]
	[DataRow(NetmodeID.SinglePlayer)]
	[DataRow(NetmodeID.MultiplayerClient)]
	[DataRow(NetmodeID.Server)]
	public void BiomesAndSpawnsSwitchAtPlayerCenter(int netMode)
	{
		Main.netMode = netMode;
		Main.dedServ = netMode == NetmodeID.Server;
		Main.screenPosition = Vector2.Zero;
		var town = new YggdrasilTownBiome();
		var kelp = new KelpCurtainBiome();
		var player = (Player)RuntimeHelpers.GetUninitializedObject(typeof(Player));
		foreach (var (y, inTown) in new[] { (BoundaryY - 1, false), (BoundaryY, true) })
		{
			player.Center = new Vector2(1300 * 16, y);
			Assert.AreEqual(inTown, town.IsBiomeActive(player));
			Assert.AreEqual(!inTown, kelp.IsBiomeActive(player));
			Assert.AreEqual(inTown, YggdrasilSpawnRegistration.InYggdrasilTown(player.Center));
			Assert.AreEqual(!inTown, YggdrasilSpawnRegistration.InKelpCurtain(player.Center));
		}
	}

	[TestMethod]
	[DataRow(16500, 1946)]
	[DataRow(18500, 102)]
	public void KelpBiomeAndSpawnsUseTheSameFixedBoundary(int tileY, int boundaryX)
	{
		var player = (Player)RuntimeHelpers.GetUninitializedObject(typeof(Player));
		player.Center = new Vector2(boundaryX * 16, tileY * 16);
		Assert.IsTrue(KelpCurtainBiome.IsKelpCurtainLayer(player));
		Assert.IsTrue(YggdrasilSpawnRegistration.InKelpCurtain(player.Center));
		player.Center -= Vector2.UnitX;
		Assert.IsFalse(KelpCurtainBiome.IsKelpCurtainLayer(player));
		Assert.IsFalse(YggdrasilSpawnRegistration.InKelpCurtain(player.Center));
	}

	[TestMethod]
	public void UpperTownLayerDoesNotDependOnCommandBlock()
	{
		YggdrasilTownBiome.BiomeCenter = Vector2.Zero;
		YggdrasilTownBiome.CheckedBiomeCenter = false;
		Assert.IsTrue(YggdrasilTownBiome.IsTownLayer(new Vector2(600 * 16, BoundaryY)));
		Assert.IsFalse(YggdrasilTownBiome.CheckedBiomeCenter);
	}

	[TestMethod]
	public void SkyAndLightingSwitchAtTheSameCameraCenter()
	{
		var sky = new YggdrasilTownBackgroundSky();
		Main.screenPosition = new Vector2(1300 * 16, BoundaryY) - new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
		Assert.IsTrue(sky.CanActive());
		Assert.IsTrue(YggdrasilTownBackground.BackgroundStratum1Active());
		Main.screenPosition -= Vector2.UnitY;
		Assert.IsFalse(sky.CanActive());
		Assert.IsFalse(YggdrasilTownBackground.BackgroundStratum1Active());
	}

	[TestMethod]
	public void UpperElevatorShaftDoesNotRecreateTownScenery()
	{
		YggdrasilTownBiome.BiomeCenter = new Point(487, 20711).ToWorldCoordinates();
		var camera = YggdrasilTownBiome.BiomeCenter + new Vector2(-240, -220) * 16;
		Assert.IsTrue(YggdrasilTownBiome.IsTownLayer(camera));
		Main.screenPosition = camera - new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
		Assert.IsFalse(new Town_Close().CanActive());

		var system = new BackgroundSystem();
		system.Load();
		// 上行时地层天空已经加载；直接放入已有图层，避免测试初始化图形资源。
		var slides = (List<BackgroundSlideBase>)typeof(BackgroundSystem).GetField("backgroundSlides", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(system)!;
		var sky = new YggdrasilTownBackgroundSky { WorldAnchor = YggdrasilTownBiome.BiomeCenter };
		slides.Add(sky);
		typeof(YggdrasilTownBiome).GetMethod("AddBackground", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [system]);
		Assert.AreSame(sky, slides.Single());
	}

	[TestMethod]
	public void RegisteredTownBuildingSkipsFurnaceInitialization()
	{
		var system = new BackgroundSystem();
		system.Load();
		var slides = (List<BackgroundSlideBase>)typeof(BackgroundSystem).GetField("backgroundSlides", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(system)!;
		var town = new YggdrasilTown_Construct();
		slides.Add(town);

		var addTownBackgrounds = typeof(YggdrasilTownBiome).GetMethod("AddTownBackgrounds", BindingFlags.Static | BindingFlags.NonPublic)!
			.CreateDelegate<Action<BackgroundSystem, Vector2>>();
		addTownBackgrounds(system, YggdrasilTownBiome.BiomeCenter + new Vector2(228, -464));
		Assert.AreSame(town, slides.Single());
	}

	[TestMethod]
	public void MainWorldDoesNotUseTownLayerCoordinates()
	{
		CurrentWorld.SetValue(null, null);
		Main.screenPosition = new Vector2(0, 400000);
		var player = (Player)RuntimeHelpers.GetUninitializedObject(typeof(Player));
		player.Center = new Vector2(160, 400000);
		Assert.IsFalse(new YggdrasilTownBiome().IsBiomeActive(player));
		Assert.IsFalse(YggdrasilTownBiome.IsTownLayer(player.Center));
	}
}
