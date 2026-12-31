using Everglow.Commons.Compatibility;
using Everglow.Yggdrasil.KelpCurtain.Items.BossSummon;
using Everglow.Yggdrasil.YggdrasilTown.Items.SummonItems;

namespace Everglow.Yggdrasil.Compatibility;

public sealed class YggdrasilFargowiltas : FargowiltasIntegration
{
	protected override void Register(Mod mutant)
	{
		AddSummon<JellyBallDaifuku>(mutant, 1.6f, () => YggdrasilWorldSystem.DownedKingJellyBall, 6);
		AddSummon<MossyRuby>(mutant, 8.5f, () => YggdrasilWorldSystem.DownedVampireMat, 25);
	}
}
