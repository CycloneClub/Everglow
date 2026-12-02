namespace Everglow.Myth.Misc.FixCoins;

public class FixCoinDamage1 : FixCoinItem
{
	public override void SSD()
	{
		Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.FixCoins.FixCoinDamage1>();
	}
}
