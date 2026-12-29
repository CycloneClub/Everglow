namespace Everglow.Yggdrasil.YggdrasilTown.Dusts.TwilightForest;

public class LaserPlatingDust : ModDust
{
	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		return new Color(dust.color.R, dust.color.G, dust.color.B, 0);
	}
}
