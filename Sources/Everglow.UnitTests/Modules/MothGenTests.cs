using System.Reflection;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Utilities;
using Terraria.WorldBuilding;

namespace Everglow.UnitTests.Modules;

[TestClass]
[DoNotParallelize]
public class MothGenTests
{
	[TestInitialize]
	public void Initialize() => Program.SavePath = string.Empty;

	[TestMethod]
	[DataRow(1498)]
	[DataRow(1502)]
	public void FindsOnlyAvailableSiteOnEitherSideOfJungle(int x)
	{
		var dimensions = (Main.maxTilesX, Main.maxTilesY, Main.rockLayer);
		var generation = (GenVars.structures, GenVars.jungleOriginX, WorldGen._genRand);
		try
		{
			(Main.maxTilesX, Main.maxTilesY, Main.rockLayer) = (4200, 1200, 451);
			GenVars.jungleOriginX = 1514;
			WorldGen._genRand = new UnifiedRandom(72);
			GenVars.structures = new StructureMap();
			// Leave exactly one 28 x 24 footprint with a two-tile margin, well below Y = 500.
			const int y = 700;
			GenVars.structures.AddProtectedStructure(new Rectangle(0, 0, x - 2, Main.maxTilesY));
			GenVars.structures.AddProtectedStructure(new Rectangle(x + 30, 0, Main.maxTilesX - x - 30, Main.maxTilesY));
			GenVars.structures.AddProtectedStructure(new Rectangle(0, 0, Main.maxTilesX, y - 2));
			GenVars.structures.AddProtectedStructure(new Rectangle(0, y + 26, Main.maxTilesX, Main.maxTilesY - y - 26));

			string configuration = new DirectoryInfo(AppContext.BaseDirectory).Parent!.Name;
			var module = Assembly.LoadFrom(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "Modules", "Myth", "bin", configuration, "net8.0", "Everglow.Myth.dll")));
			var generator = module.GetType("Everglow.Myth.TheFirefly.WorldGeneration.MothLand", true)!;
			var find = generator.GetMethod("CocoonPos", BindingFlags.NonPublic | BindingFlags.Static)!;
			Assert.AreEqual(new Point16(x, y), (Point16?)find.Invoke(null, null));
		}
		finally
		{
			(Main.maxTilesX, Main.maxTilesY, Main.rockLayer) = dimensions;
			(GenVars.structures, GenVars.jungleOriginX, WorldGen._genRand) = generation;
		}
	}
}
