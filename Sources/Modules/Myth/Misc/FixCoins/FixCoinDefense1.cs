namespace Everglow.Myth.Misc.FixCoins;

public class FixCoinDefense1 : FixCoinItem
{
	public override void SSD()
	{
		Item.shoot = ModContent.ProjectileType<Projectiles.Typeless.FixCoins.FixCoinDefense1>();
	}
}
