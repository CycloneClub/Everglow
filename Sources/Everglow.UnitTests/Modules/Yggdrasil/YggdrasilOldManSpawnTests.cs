using System.Reflection;
using System.Runtime.CompilerServices;
using Everglow.Commons.Mechanics;
using Everglow.SubSpace;
using Everglow.Yggdrasil;
using SubworldLibrary;
using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace Everglow.UnitTests.Modules.Yggdrasil;

[TestClass]
[DoNotParallelize]
public class YggdrasilOldManSpawnTests
{
	public enum WorldKind
	{
		MainWorld,
		Yggdrasil,
		Room,
		OtherMod,
	}

	private sealed class TestMod(string name) : Mod
	{
		public override string Name => name;
	}

	[TestInitialize]
	public void Initialize()
	{
		Program.SavePath = string.Empty;
	}

	[TestMethod]
	[DataRow(WorldKind.MainWorld, false, NetmodeID.SinglePlayer, 1)]
	[DataRow(WorldKind.Yggdrasil, false, NetmodeID.SinglePlayer, 0)]
	[DataRow(WorldKind.Room, false, NetmodeID.SinglePlayer, 0)]
	[DataRow(WorldKind.OtherMod, false, NetmodeID.SinglePlayer, 1)]
	[DataRow(WorldKind.MainWorld, true, NetmodeID.SinglePlayer, 0)]
	[DataRow(WorldKind.Yggdrasil, true, NetmodeID.SinglePlayer, 0)]
	[DataRow(WorldKind.Yggdrasil, false, NetmodeID.Server, 0)]
	public void TownSpawnSuppressesVanillaArrivalsOnlyInEverglowSubworlds(WorldKind world, bool downedSkeletron, int netMode, int expectedOldMen)
	{
		var currentWorld = typeof(SubworldSystem).GetField("current", BindingFlags.Static | BindingFlags.NonPublic)!;
		var spawnCounter = typeof(Main).GetField("checkForSpawns", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)!;
		var spawn = typeof(Main).GetMethod("UpdateTime_SpawnTownNPCs", BindingFlags.Static | BindingFlags.NonPublic)!;
		object? oldWorld = currentWorld.GetValue(null);
		object? oldCounter = spawnCounter.GetValue(null);
		var oldNpcs = Main.npc;
		var oldPlayers = Main.player;
		var oldCanSpawn = Main.townNPCCanSpawn;
		var oldBestiary = Main.BestiaryDB;
		var oldRandom = Main.rand;
		int oldNetMode = Main.netMode;
		bool oldDedServ = Main.dedServ;
		bool oldDowned = NPC.downedBoss3;
		int oldDungeonX = Main.dungeonX;
		int oldDungeonY = Main.dungeonY;
		int oldPriority = WorldGen.prioritizedTownNPCType;
		double oldRate = Main.desiredWorldTilesUpdateRate;
		CreativePowerManager.Initialize();
		var freezeTime = CreativePowerManager.Instance.GetPower<CreativePowers.FreezeTime>();
		bool frozen = freezeTime.Enabled;
		var system = new EverglowSystem();
		var mod = new TestMod("Everglow");
		var owner = typeof(ModType).GetProperty(nameof(ModType.Mod))!;
		owner.SetValue(system, mod);
		Subworld? subworld = world switch
		{
			WorldKind.MainWorld => null,
			WorldKind.Yggdrasil => new YggdrasilWorld(),
			_ => new RoomWorld(),
		};
		if (subworld != null)
		{
			owner.SetValue(subworld, world == WorldKind.OtherMod ? new TestMod("OtherMod") : mod);
		}
		bool suppressVanilla = world is WorldKind.Yggdrasil or WorldKind.Room;
		system.Load();
		try
		{
			Assert.IsFalse(frozen, "The spawn test requires world updates to be enabled.");
			currentWorld.SetValue(null, subworld);
			Main.npc = Enumerable.Range(0, Main.maxNPCs + 1).Select(i => new NPC { whoAmI = i }).ToArray();
			Main.player = Enumerable.Range(0, Main.maxPlayers + 1).Select(_ => (Player)RuntimeHelpers.GetUninitializedObject(typeof(Player))).ToArray();
			Main.townNPCCanSpawn = new bool[NPCID.Count + 1];
			Main.townNPCCanSpawn[NPCID.Guide] = true;
			Main.townNPCCanSpawn[NPCID.Count] = true;
			Main.BestiaryDB = new BestiaryDatabase();
			Main.rand = new UnifiedRandom(1);
			Main.netMode = netMode;
			Main.dedServ = true;
			system.OnWorldLoad();
			Assert.AreEqual(!suppressVanilla, Main.townNPCCanSpawn[NPCID.Guide]);
			Assert.IsTrue(Main.townNPCCanSpawn[NPCID.Count], "Modded residents must remain eligible.");
			Main.desiredWorldTilesUpdateRate = 1;
			Main.dungeonX = 100;
			Main.dungeonY = 100;
			NPC.downedBoss3 = downedSkeletron;
			spawnCounter.SetValue(null, 7200);

			spawn.Invoke(null, null);

			Assert.AreEqual(expectedOldMen, Main.npc.Count(npc => npc.active && npc.type == NPCID.OldMan));
			if (suppressVanilla)
			{
				Assert.IsFalse(Main.townNPCCanSpawn.Take(NPCID.Count).Any(eligible => eligible));
				Assert.AreEqual(0, WorldGen.prioritizedTownNPCType);
			}
			else
			{
				Assert.IsTrue(Main.townNPCCanSpawn[NPCID.Guide]);
			}
			Assert.AreEqual(downedSkeletron, NPC.downedBoss3, "The hook must not modify boss progression.");
		}
		finally
		{
			system.Unload();
			currentWorld.SetValue(null, oldWorld);
			spawnCounter.SetValue(null, oldCounter);
			Main.npc = oldNpcs;
			Main.player = oldPlayers;
			Main.townNPCCanSpawn = oldCanSpawn;
			Main.BestiaryDB = oldBestiary;
			Main.rand = oldRandom;
			Main.netMode = oldNetMode;
			Main.dedServ = oldDedServ;
			Main.desiredWorldTilesUpdateRate = oldRate;
			Main.dungeonX = oldDungeonX;
			Main.dungeonY = oldDungeonY;
			WorldGen.prioritizedTownNPCType = oldPriority;
			NPC.downedBoss3 = oldDowned;
		}
	}
}
