namespace Everglow.Yggdrasil.YggdrasilTown.Dusts;

public class YggdrasilAmberFlame : ModDust
{
	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		Color c = lightColor;
		c.A = 20;
		return c;
	}
}
