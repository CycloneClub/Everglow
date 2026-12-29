using Everglow.Myth.TheTusk.WorldGeneration;
using SubworldLibrary;

namespace Everglow.Myth.TheTusk;

public class TuskGlobalNPC : GlobalNPC
{
	public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
	{
		if (SubworldSystem.IsActive<TuskWorld>())
		{
			spawnRate = 0;
			maxSpawns = 0;
		}
	}

	public override void EditSpawnPool(IDictionary<int, float> pool, NPCSpawnInfo spawnInfo)
	{
		if (SubworldSystem.IsActive<TuskWorld>())
		{
			foreach (int type in pool.Keys.Where(type => type < NPCID.Count).ToArray())
			{
				pool.Remove(type);
			}
		}
	}
}
