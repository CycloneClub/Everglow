namespace Everglow.Yggdrasil.YggdrasilTown.Dusts;

public class JellyBallDashBubbleDust : ModDust
{
	public override bool Update(Dust dust)
	{
		Lighting.AddLight(dust.position + new Vector2(4), new Vector3(0f * dust.scale, 0.1f * dust.scale, dust.scale) * 0.5f);
		dust.velocity *= 0;
		dust.noGravity = true;
		dust.scale *= 0.9f;
		if (dust.scale < 0.05f)
		{
			dust.active = false;
		}
		return false;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		return lightColor;
	}
}
