using Everglow.Myth;
using Everglow.Myth.TheFirefly.Items.SummonItems;
using Everglow.Yggdrasil;
using Everglow.Yggdrasil.KelpCurtain.Items.BossSummon;
using Everglow.Yggdrasil.YggdrasilTown.Items.SummonItems;
using Terraria;
using Terraria.ModLoader;

namespace Everglow.Compatibility;

public sealed class FargowiltasIntegration : ModSystem
{
	public override void PostSetupContent()
	{
		if (!ModLoader.TryGetMod("Fargowiltas", out var mutant))
		{
			return;
		}

		// Mutant 只出售直接召唤 Boss 的物品。血灯笼由 IntegrationShops 加入 Abominationn 的商店。
		AddSummon<JellyBallDaifuku>(1.6f, () => YggdrasilWorldSystem.DownedKingJellyBall, 6);
		AddSummon<EvilCocoon>(5.5f, () => DownedBossSystem.downedMoth, 10);
		AddSummon<MossyRuby>(8.5f, () => YggdrasilWorldSystem.DownedVampireMat, 25);

		void AddSummon<T>(float progression, Func<bool> downed, int gold)
			where T : ModItem
		{
			mutant.Call("AddSummon", progression, ModContent.ItemType<T>(), downed, Item.buyPrice(gold: gold));
		}
	}
}
