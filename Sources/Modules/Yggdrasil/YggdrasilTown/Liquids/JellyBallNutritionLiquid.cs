using Everglow.Yggdrasil.Common;
using ModLiquidLib.ModLoader;

namespace Everglow.Yggdrasil.YggdrasilTown.Liquids;

public class JellyBallNutritionLiquid : ModLiquid
{
	/// <summary>
	/// Permanent health and mana gained by staying submerged in Jelly Ball nutrition liquid.
	/// </summary>
	public const int MaxUse = 10;

	public const int LifePerUse = 5;

	public const int ManaPerUse = 5;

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

	public override void CanPlayerDrown(Player player, ref bool isDrowning)
	{
		player.GetModPlayer<YggdrasilPlayer>().InJellyBallNutrition = isDrowning;
	}
}
