using Everglow.Commons.Compatibility;
using Everglow.Myth.TheFirefly.Items.SummonItems;

namespace Everglow.Myth.Compatibility;

public sealed class MythFargowiltas : FargowiltasIntegration
{
	protected override void Register(Mod mutant)
	{
		AddSummon<EvilCocoon>(mutant, 5.5f, () => DownedBossSystem.downedMoth, 10);
	}
}
