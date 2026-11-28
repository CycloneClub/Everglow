using Everglow.Yggdrasil.KelpCurtain.Projectiles.TileEffect;
using Everglow.Yggdrasil.KelpCurtain.Tiles.DeathJadeLake.LightningMechanism;
using Everglow.Yggdrasil.YggdrasilTown.Projectiles.TileEffects;
using ModLiquidLib.ModLoader;
using Terraria.DataStructures;
using static Everglow.Yggdrasil.KelpCurtain.Tiles.DeathJadeLake.LightningMechanism.UnderwaterLightningMechanismEntity;

namespace Everglow.Yggdrasil.YggdrasilTown.Liquids;

public class JellyBallNutritionLiquid : ModLiquid
{
	public override void SetStaticDefaults()
	{
		// 取原版水（0.5）和蜂蜜（0.25）的移动倍率中点。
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
}
