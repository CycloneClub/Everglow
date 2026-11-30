using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Dusts;
using ModLiquidLib.ModLoader;

namespace Everglow.Yggdrasil.YggdrasilTown.Liquids;

public class JellyBallNutritionLiquid : ModLiquid
{
	public override void SetStaticDefaults()
	{
		// Between honey and water.
		const float movementMultiplier = 0.375f;
		PlayerMovementMultiplier = movementMultiplier;
		StopWatchMPHMultiplier = movementMultiplier;
		NPCMovementMultiplierDefault = movementMultiplier;
		ProjectileMovementMultiplier = movementMultiplier;

		SplashDustType = DustID.Water;
		SplashSound = SoundID.SplashWeak;
		AddMapEntry(new Color(95, 181, 235));
	}

	public override int ChooseWaterfallStyle(int i, int j) => ModContent.GetInstance<JellyBallNutritionWaterfall>().Slot;

	public override int LiquidMerge(int i, int j, int otherLiquid) => base.LiquidMerge(i, j, otherLiquid);

	public override void OnPlayerCollision(Player player)
	{
		base.OnPlayerCollision(player);
	}

	public override void CanPlayerDrown(Player player, ref bool isDrowning)
	{
		if (isDrowning
			&& YggdrasilWorld.InYggdrasil
			&& player.active
			&& !player.dead
			&& player.InModBiome<JellyBallHotbedBiome>())
		{
			player.GetModPlayer<YggdrasilPlayer>().UpdateInJellyBallNutritionLiquid();
			Dust dust = Dust.NewDustDirect(player.position - new Vector2(5), player.width, player.height, ModContent.DustType<JellyballTorchDust>());
			dust.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
			dust.frame = new Rectangle(Main.rand.Next(3) * 10, 0, 10, 10);
			dust.alpha = 0;
			dust.scale = Main.rand.NextFloat(0.95f, 2.25f);
		}
		else
		{
			player.GetModPlayer<YggdrasilPlayer>().JellyBallNutritionTimer = 0;
		}
		base.CanPlayerDrown(player, ref isDrowning);
	}
}
