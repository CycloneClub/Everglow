using Everglow.Commons.Compatibility;
using Everglow.Myth.Acytaea.NPCs;
using Everglow.Myth.LanternMoon.Items;
using Everglow.Myth.LanternMoon.NPCs;
using Everglow.Myth.LanternMoon.NPCs.LanternGhostKing;
using Everglow.Myth.TheFirefly.Items.SummonItems;
using Everglow.Myth.TheFirefly.NPCs.Bosses;
using Everglow.Myth.TheTusk.NPCs.BloodTusk;
using Terraria.Localization;

namespace Everglow.Myth.Compatibility;

public sealed class MythBossChecklist : BossChecklistIntegration
{
	protected override void Register(Mod checklist)
	{
		LogBoss<BloodTusk>(checklist, 2.6f, () => DownedBossSystem.downedTusk);
		LogBoss<CorruptMoth>(checklist, 5.5f, () => DownedBossSystem.downedMoth, ModContent.ItemType<EvilCocoon>());
		LogBoss<Acytaea_Boss>(checklist, 10.5f, () => DownedBossSystem.downedAcytaea);

		Func<bool> cleared = () => DownedBossSystem.downedLanternGhostKing;
		int lamp = ModContent.ItemType<BloodLamp>();
		LogEvent<LanternMoonNPC>(checklist, "LanternMoon", 13.3f, cleared, lamp, Language.GetText("Mods.Everglow.Bestiary.Invasions.LanternMoon"));
		LogBoss<LanternGhostKing>(checklist, 13.35f, cleared, lamp);
	}
}
