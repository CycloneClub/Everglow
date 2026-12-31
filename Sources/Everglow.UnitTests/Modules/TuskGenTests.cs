using System.Reflection;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using Terraria.Utilities;

namespace Everglow.UnitTests.Modules;

[TestClass]
[DoNotParallelize]
public class TuskGenTests
{
	private readonly List<Action> restore = [];

	[TestInitialize]
	public void Initialize()
	{
		Program.SavePath = string.Empty;
		int width = Main.maxTilesX;
		int height = Main.maxTilesY;
		restore.Add(() => (Main.maxTilesX, Main.maxTilesY) = (width, height));
		Main.maxTilesX = Main.maxTilesY = 128;
		Preserve<TileTypeData>();
		Preserve<WallTypeData>();
		Preserve<TileWallWireStateData>();
		Preserve<TileWallBrightnessInvisibilityData>();
		Preserve<LiquidData>();

		bool gen = WorldGen.gen;
		bool generating = WorldGen.generatingWorld;
		var random = WorldGen._genRand;
		restore.Add(() =>
		{
			WorldGen.gen = gen;
			WorldGen.generatingWorld = generating;
			WorldGen._genRand = random;
		});
		WorldGen.gen = WorldGen.generatingWorld = true;
		WorldGen._genRand = new UnifiedRandom(42);
		On_WorldGen.KillTile_GetTileDustAmount += SkipDust;
		restore.Add(() => On_WorldGen.KillTile_GetTileDustAmount -= SkipDust);
		// The test host skips tML registration. Run the real KillTile and TileFrame with no global hooks.
		foreach (var hook in typeof(TileLoader).GetFields(BindingFlags.Static | BindingFlags.NonPublic))
		{
			if (hook.Name.StartsWith("Hook", StringComparison.Ordinal) && hook.FieldType.IsArray && hook.GetValue(null) == null)
			{
				hook.SetValue(null, Array.CreateInstance(hook.FieldType.GetElementType()!, 0));
				restore.Add(() => hook.SetValue(null, null));
			}
		}
		foreach (int type in new[] { TileID.Trees, TileID.PalmTree, TileID.Chairs })
		{
			bool important = Main.tileFrameImportant[type];
			restore.Add(() => Main.tileFrameImportant[type] = important);
			Main.tileFrameImportant[type] = true;
		}

		// Tests run without tML's tile registration. Supply a two-row object for the boundary case.
		var field = typeof(TileObjectData).GetField("_data", BindingFlags.Static | BindingFlags.NonPublic)!;
		var previous = field.GetValue(null);
		restore.Add(() => field.SetValue(null, previous));
		var chair = new TileObjectData();
		typeof(TileObjectData).GetMethod("SetupBaseObject", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(chair, null);
		chair.Width = 1;
		chair.Height = 2;
		chair.CoordinateHeights = [16, 18];
		chair.CoordinateWidth = 16;
		chair.CoordinatePadding = 2;
		var objects = Enumerable.Repeat<TileObjectData>(null!, TileID.Count).ToList();
		objects[TileID.Chairs] = chair;
		field.SetValue(null, objects);
		Place(64, 52, TileID.Stone); // The array center is 12 tiles below the first occupied tile.
	}

	private static int SkipDust(On_WorldGen.orig_KillTile_GetTileDustAmount orig, bool fail, Tile tile, int i, int j) => 0;

	[TestCleanup]
	public void Cleanup()
	{
		foreach (var action in restore)
		{
			action();
		}
	}

	[TestMethod]
	[DataRow((int)TileID.Trees)]
	[DataRow((int)TileID.PalmTree)]
	[DataRow((int)TileID.Cactus)]
	public void RemovesEntirePlantButKeepsUnrelatedTiles(int type)
	{
		for (int y = 22; y <= 42; y++)
		{
			Place(70, y, (ushort)type);
		}
		Place(70, 43, type == TileID.Trees ? TileID.Grass : TileID.Sand);
		if (type != TileID.PalmTree)
		{
			Place(71, 26, (ushort)type).TileFrameX = 66;
			Main.tile[71, 26].TileFrameY = 198;
			Place(71, 42, (ushort)type).TileFrameX = 22;
			Main.tile[71, 42].TileFrameY = 132;
		}
		Place(90, 38, (ushort)type);
		var top = Main.tile[70, 22];
		top.WallType = WallID.Stone;
		top.RedWire = true;
		Build();
		Assert.IsFalse(top.HasTile);
		Assert.IsFalse(Main.tile[71, 26].HasTile);
		Assert.IsFalse(Main.tile[71, 42].HasTile);
		Assert.IsTrue(Main.tile[90, 38].HasTile);
		Assert.AreEqual((ushort)WallID.Stone, top.WallType);
		Assert.IsTrue(top.RedWire);
		Assert.IsTrue(Main.tile[64, 78].HasTile);
	}

	[TestMethod]
	public void ClearsTreeWhenOnlyItsSupportIsInside()
	{
		for (int y = 26; y <= 34; y++)
		{
			Place(64, y, TileID.Trees);
		}
		Place(64, 35, TileID.Grass);
		Build();
		Assert.IsFalse(Main.tile[64, 34].HasTile);
		Assert.IsFalse(Main.tile[64, 26].HasTile);
	}

	[TestMethod]
	public void FollowsOverhangingBranchToItsRootWithoutFellingTheTouchingTree()
	{
		foreach (int x in new[] { 94, 97 })
		{
			for (int y = 55; y <= 70; y++)
			{
				Place(x, y, TileID.Trees);
			}
			Place(x, 71, TileID.Grass);
		}
		// Vanilla leafy branch frames point back to the trunk. Only x = 93 enters the circle.
		Place(93, 60, TileID.Trees).TileFrameX = 44;
		Place(95, 60, TileID.Trees).TileFrameX = 66;
		Place(96, 60, TileID.Trees).TileFrameX = 44;
		Main.tile[93, 60].TileFrameY = Main.tile[95, 60].TileFrameY = Main.tile[96, 60].TileFrameY = 198;
		Build();
		Assert.IsFalse(Main.tile[94, 70].HasTile);
		Assert.IsFalse(Main.tile[94, 55].HasTile);
		Assert.IsFalse(Main.tile[95, 60].HasTile);
		Assert.IsTrue(Main.tile[94, 71].HasTile);
		Assert.IsTrue(Main.tile[96, 60].HasTile);
		Assert.IsTrue(Main.tile[97, 70].HasTile);
	}

	[TestMethod]
	public void ClearsOnlyTheAffectedVineAndTheCompleteBoundaryObject()
	{
		for (int y = 93; y <= 100; y++)
		{
			Place(64, y, y == 96 ? TileID.VineFlowers : TileID.Vines);
		}
		Place(65, 96, TileID.Vines);
		Place(64, 34, TileID.Chairs);
		Place(64, 35, TileID.Chairs).TileFrameY = 18;
		Build();
		Assert.IsFalse(Main.tile[64, 100].HasTile);
		Assert.IsTrue(Main.tile[65, 96].HasTile);
		Assert.IsFalse(Main.tile[64, 34].HasTile);
		Assert.IsFalse(Main.tile[64, 35].HasTile);
	}

	[TestMethod]
	public void RejectsContainerBeforeRemovingAnyPlants()
	{
		Place(52, 42, TileID.Trees);
		Place(70, 64, TileID.Containers);
		Build();
		Assert.IsTrue(Main.tile[52, 42].HasTile);
		Assert.IsTrue(Main.tile[70, 64].HasTile);
		Assert.IsFalse(Main.tile[64, 78].HasTile);
	}

	private static Tile Place(int x, int y, ushort type)
	{
		var tile = Main.tile[x, y];
		tile.TileType = type;
		tile.HasTile = true;
		return tile;
	}

	private static void Build()
	{
		string configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
		var module = Assembly.LoadFrom(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Modules", "Myth", "bin", configuration, "net8.0", "Everglow.Myth.dll")));
		var generator = module.GetType("Everglow.Myth.TheTusk.WorldGeneration.TuskGen", true)!;
		generator.GetMethod("BuildTuskArray")!.Invoke(null, [64, 52]);
	}

	private void Preserve<T>()
		where T : unmanaged, ITileData
	{
		var data = Main.tile.GetData<T>();
		for (int x = 0; x < Main.maxTilesX; x++)
		{
			int start = x * Main.tile.Height;
			var previous = data[start..(start + Main.maxTilesY)];
			restore.Add(() => previous.CopyTo(data, start));
			Array.Clear(data, start, Main.maxTilesY);
		}
	}
}
