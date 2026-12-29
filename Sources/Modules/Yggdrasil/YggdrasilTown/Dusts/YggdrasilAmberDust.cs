namespace Everglow.Yggdrasil.YggdrasilTown.Dusts;

public class YggdrasilAmberDust : ModDust
{
	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		Color c = lightColor;
		c.A = 120;
		return c;
	}
}
