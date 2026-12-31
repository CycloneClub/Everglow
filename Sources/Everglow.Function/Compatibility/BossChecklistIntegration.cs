using Terraria.Localization;

namespace Everglow.Commons.Compatibility;

public abstract class BossChecklistIntegration : ModSystem
{
	public sealed override void PostSetupContent()
	{
		if (ModLoader.TryGetMod("BossChecklist", out var checklist) && checklist.Version >= new Version(1, 6))
		{
			Register(checklist);
		}
	}

	protected abstract void Register(Mod checklist);

	protected void LogBoss<T>(Mod checklist, float progression, Func<bool> downed, int summon = 0)
		where T : ModNPC
	{
		// Boss Checklist 的内部名称只允许字母和数字。
		string name = typeof(T).Name.Replace("_", string.Empty);
		checklist.Call("LogBoss", Mod, name, progression, downed, ModContent.NPCType<T>(), SpawnData(name, summon));
	}

	protected void LogEvent<T>(Mod checklist, string name, float progression, Func<bool> downed, int summon, LocalizedText displayName)
		where T : ModNPC
	{
		var enemies = Mod.GetContent<ModNPC>().OfType<T>().Select(npc => npc.Type).ToList();
		var data = SpawnData(name, summon);
		data["displayName"] = displayName;
		checklist.Call("LogEvent", Mod, name, progression, downed, enemies, data);
	}

	private static Dictionary<string, object> SpawnData(string name, int item)
	{
		var data = new Dictionary<string, object>
		{
			["spawnInfo"] = Language.GetText($"Mods.Everglow.Integrations.BossChecklist.{name}"),
		};
		if (item > 0)
		{
			data["spawnItems"] = item;
		}
		return data;
	}
}
