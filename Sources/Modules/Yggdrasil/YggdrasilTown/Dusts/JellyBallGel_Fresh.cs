namespace Everglow.Yggdrasil.YggdrasilTown.Dusts;

public class JellyBallGel_Fresh : ModDust
{
	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		return lightColor * 0.85f;
	}
}
