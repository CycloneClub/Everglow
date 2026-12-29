namespace Everglow.Myth.Misc.FixCoins;

public class FixCoinSpeed1 : FixCoinItem
{
	public override void SSD()
	{
		Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.FixCoins.FixCoinSpeed1>();
	}
}
