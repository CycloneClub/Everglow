using Everglow.Myth;
using Everglow.Myth.Acytaea.NPCs;
using Everglow.Myth.LanternMoon.Items;
using Everglow.Myth.LanternMoon.NPCs;
using Everglow.Myth.LanternMoon.NPCs.LanternGhostKing;
using Everglow.Myth.TheFirefly.Items.SummonItems;
using Everglow.Myth.TheFirefly.NPCs.Bosses;
using Everglow.Myth.TheTusk.NPCs.BloodTusk;
using Everglow.Yggdrasil;
using Everglow.Yggdrasil.KelpCurtain.Items.BossSummon;
using Everglow.Yggdrasil.KelpCurtain.NPCs.VampireMat;
using Everglow.Yggdrasil.YggdrasilTown.Items.SummonItems;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.KingJellyBall;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.SquamousShell;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Everglow.Compatibility;

public sealed class BossIntegrations : ModSystem
{
	public override void PostSetupContent()
	{
		if (!ModLoader.TryGetMod("BossChecklist", out var checklist) || checklist.Version < new Version(1, 6))
		{
			return;
		}

		Register<KingJellyBall>(1.6f, () => YggdrasilWorldSystem.DownedKingJellyBall, ModContent.ItemType<JellyBallDaifuku>());
		Register<SquamousShell>(2.3f, () => YggdrasilWorldSystem.DownedSquamousShell);
		Register<BloodTusk>(2.6f, () => DownedBossSystem.downedTusk);
		Register<CorruptMoth>(5.5f, () => DownedBossSystem.downedMoth, ModContent.ItemType<EvilCocoon>());
		Register<VampireMat>(8.5f, () => YggdrasilWorldSystem.DownedVampireMat, ModContent.ItemType<MossyRuby>());
		Register<Acytaea_Boss>(10.5f, () => DownedBossSystem.downedAcytaea);

		Func<bool> cleared = () => DownedBossSystem.downedLanternGhostKing;
		int lamp = ModContent.ItemType<BloodLamp>();
		var enemies = Mod.GetContent<ModNPC>().OfType<LanternMoonNPC>().Select(npc => npc.Type).ToList();
		var data = SpawnData("LanternMoon", lamp);
		data["displayName"] = Language.GetText("Mods.Everglow.Bestiary.Invasions.LanternMoon");
		checklist.Call("LogEvent", Mod, "LanternMoon", 13.3f, cleared, enemies, data);
		Register<LanternGhostKing>(13.35f, cleared, lamp);

		void Register<T>(float progression, Func<bool> downed, int summon = 0)
			where T : ModNPC
		{
			// Boss Checklist 的内部名称只允许字母和数字。
			string name = typeof(T).Name.Replace("_", string.Empty);
			checklist.Call("LogBoss", Mod, name, progression, downed, ModContent.NPCType<T>(), SpawnData(name, summon));
		}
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
