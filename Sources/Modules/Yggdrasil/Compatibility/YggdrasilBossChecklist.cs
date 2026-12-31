using Everglow.Commons.Compatibility;
using Everglow.Yggdrasil.KelpCurtain.Items.BossSummon;
using Everglow.Yggdrasil.KelpCurtain.NPCs.VampireMat;
using Everglow.Yggdrasil.YggdrasilTown.Items.SummonItems;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.KingJellyBall;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.SquamousShell;

namespace Everglow.Yggdrasil.Compatibility;

public sealed class YggdrasilBossChecklist : BossChecklistIntegration
{
	protected override void Register(Mod checklist)
	{
		LogBoss<KingJellyBall>(checklist, 1.6f, () => YggdrasilWorldSystem.DownedKingJellyBall, ModContent.ItemType<JellyBallDaifuku>());
		LogBoss<SquamousShell>(checklist, 2.3f, () => YggdrasilWorldSystem.DownedSquamousShell);
		LogBoss<VampireMat>(checklist, 8.5f, () => YggdrasilWorldSystem.DownedVampireMat, ModContent.ItemType<MossyRuby>());
	}
}
