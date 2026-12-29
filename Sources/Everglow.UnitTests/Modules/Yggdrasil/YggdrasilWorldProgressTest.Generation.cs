using Everglow.Yggdrasil;
using Everglow.Yggdrasil.KelpCurtain.NPCs.VampireMat;
using Everglow.Yggdrasil.WorldGeneration;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Microsoft.Xna.Framework;
using SubworldLibrary;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Everglow.UnitTests.Modules.Yggdrasil;

public partial class YggdrasilWorldProgressTest
{
	[TestMethod]
	public void FirstSaveSurvivesRestartAndPreservesTwilightBiome()
	{
		SetGeneratedData();
		YggdrasilWorldSystem.DownedKingJellyBall = true;
		var tag = new TagCompound();
		system.SaveWorldData(tag);
		Assert.IsTrue(tag.ContainsKey(nameof(YggdrasilWorldSystem.DownedKingJellyBall)));
		Assert.IsFalse(tag.ContainsKey(nameof(KelpCurtainGeneration.VampireMatCaveCenter)));
		Assert.IsFalse(tag.ContainsKey(nameof(YggdrasilTownGeneration.YggdrasilTownTopLeft)));
		using var stream = new MemoryStream();
		TagIO.ToStream(tag, stream);

		system.OnWorldUnload();
		Assert.IsEmpty(YggdrasilWorld.TwilightBubbles);
		CurrentWorld.SetValue(null, new YggdrasilWorld());
		var restarted = new YggdrasilWorldSystem();
		restarted.ClearWorld();
		stream.Position = 0;
		restarted.LoadWorldData(TagIO.FromStream(stream));
		AssertGeneratedData();
		Assert.IsTrue(YggdrasilWorldSystem.DownedKingJellyBall);

		var player = new Player { Center = new Point(310, 19500).ToWorldCoordinates() };
		var biome = new TwilightForsetAndRelic();
		Assert.IsTrue(biome.IsBiomeActive(player));
		Assert.IsFalse(biome.IsTheCenterRelic);
		player.Center += new Vector2(120 * 16, 0);
		Assert.IsFalse(biome.IsBiomeActive(player));
	}

	[TestMethod]
	public void MissingGenerationFieldsUseDefaultsAndPreserveLegacyProgress()
	{
		SetGeneratedData();
		var legacy = new TagCompound { [nameof(YggdrasilWorldSystem.DownedSquamousShell)] = true };
		system.LoadWorldData(legacy);
		Assert.IsTrue(YggdrasilWorldSystem.DownedSquamousShell);
		Assert.IsEmpty(YggdrasilWorld.TwilightBubbles);
		Assert.AreEqual(Point.Zero, YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter);
		var biome = new TwilightForsetAndRelic();
		Assert.IsTrue(biome.IsBiomeActive(new Player { Center = YggdrasilTownGeneration.TwilightRelicCenter.ToWorldCoordinates() }));

		legacy[nameof(YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter)] = new int[] { 620, 18600 };
		system.LoadWorldData(legacy);
		Assert.IsEmpty(YggdrasilWorld.TwilightBubbles);
		Assert.AreEqual(new Point(620, 18600), YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter);
	}

	[TestMethod]
	public void NoSystemTagKeepsDefaultsAndUsesFixedStratumBoundary()
	{
		// 旧档没有系统条目时，tML 会跳过 LoadWorldData。限制 OnLoad 的地形扫描范围。
		Main.maxTilesX = 100;
		Main.maxTilesY = 500;
		var center = YggdrasilTownBiome.BiomeCenter;
		bool checkedCenter = YggdrasilTownBiome.CheckedBiomeCenter;
		try
		{
			var boundary = YggdrasilWorldGeneration.Layer2To3Boundary.Value;
			SubworldSystem.Current.OnLoad();
			Assert.IsEmpty(YggdrasilWorld.TwilightBubbles);
			Assert.AreEqual(Point.Zero, YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter);
			Assert.IsTrue(boundary == YggdrasilWorldGeneration.Layer2To3Boundary.Value);
			Assert.AreEqual(264, boundary.Length);
			Assert.AreEqual(new Vector2(1980, 15750), boundary[0]);

			var saved = new TagCompound();
			system.SaveWorldData(saved);
			Assert.IsFalse(saved.ContainsKey(nameof(YggdrasilWorld.TwilightBubbles)));
			Assert.IsFalse(saved.ContainsKey(nameof(YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter)));
		}
		finally
		{
			YggdrasilTownBiome.BiomeCenter = center;
			YggdrasilTownBiome.CheckedBiomeCenter = checkedCenter;
		}
	}

	[TestMethod]
	public void FixedCoordinatesFollowWorldSizeWithoutGeneration()
	{
		Main.maxTilesX = 2000;
		Main.maxTilesY = 21000;
		Assert.AreEqual(new Point(1425, 20534), YggdrasilTownGeneration.YggdrasilTownTopLeft + new Point(1195, 134));
		Assert.AreEqual(new Vector2(11000, 300392), KelpCurtainGeneration.VampireMatCaveCenter);

		Main.maxTilesX = 1000;
		Main.maxTilesY = 1000;
		Assert.AreEqual(new Point(230, 400), YggdrasilTownGeneration.YggdrasilTownTopLeft);
		Assert.AreEqual(new Point(343, 894).ToWorldCoordinates(), KelpCurtainGeneration.VampireMatCaveCenter);
	}

	[TestMethod]
	public void VampireMatUsesRestoredCaveForCombatBoundaryAndRelease()
	{
		Main.maxTilesX = 2000;
		Main.maxTilesY = 21000;
		var previous = Main.player[0];
		try
		{
			var boss = new VampireMat();
			typeof(ModType<NPC>).GetProperty("Entity")!.SetValue(boss, new NPC { target = 0 });
			Vector2 center = new Point(687, 18774).ToWorldCoordinates();
			var player = Main.player[0] = new Player { Center = center + new Vector2(960, 0) };
			Assert.IsTrue(boss.PlayerInCave());
			player.Center += Vector2.UnitX;
			Assert.IsFalse(boss.PlayerInCave());
			boss.ReleasePlayer();
			Assert.AreEqual(center + new Vector2(720, 0), player.Center);
		}
		finally
		{
			Main.player[0] = previous;
		}
	}

	[TestMethod]
	public void WorldUnloadClearsGeneratedDataAndTerrainCaches()
	{
		SetGeneratedData();
		var boundary = YggdrasilWorldGeneration.Layer2To3Boundary.Value;

		CurrentWorld.SetValue(null, null);
		system.OnWorldUnload();
		Assert.IsEmpty(YggdrasilWorld.TwilightBubbles);
		Assert.AreEqual(Point.Zero, YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter);
		Assert.IsTrue(boundary == YggdrasilWorldGeneration.Layer2To3Boundary.Value);
	}

	private static void SetGeneratedData()
	{
		Main.maxTilesX = 2000;
		Main.maxTilesY = 21000;
		YggdrasilWorld.TwilightBubbles.Add(new(new Vector2(310, 19500), 120f));
		YggdrasilWorld.TwilightBubbles.Add(new(new Vector2(1620, 19750), 150.5f));
		YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter = new Point(620, 18613);
	}

	private static void AssertGeneratedData()
	{
		Assert.HasCount(2, YggdrasilWorld.TwilightBubbles);
		Assert.AreEqual(new Vector2(310, 19500), YggdrasilWorld.TwilightBubbles[0].Center);
		Assert.AreEqual(120f, YggdrasilWorld.TwilightBubbles[0].Radius);
		Assert.AreEqual(new Vector2(1620, 19750), YggdrasilWorld.TwilightBubbles[1].Center);
		Assert.AreEqual(150.5f, YggdrasilWorld.TwilightBubbles[1].Radius);
		Assert.AreEqual(new Point(620, 18613), YggdrasilWorld.KelpCurtain_IsleOfBloom_CaveCenter);
	}
}
