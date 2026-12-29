namespace Everglow.Myth.Misc.FixCoins;

public class FixCoinMelee1 : FixCoinItem
{
	public override void SSD()
	{
		Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.FixCoins.FixCoinMelee1>();
	}
}
