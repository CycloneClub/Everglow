namespace Everglow.Yggdrasil.YggdrasilTown.Dusts;

public class JellyballTorchDust : ModDust
{
	public override void OnSpawn(Dust dust)
	{
	}

	public override bool Update(Dust dust)
	{
		Lighting.AddLight(dust.position, new Vector3(0f, 0f, 0.8f) * dust.scale);
		dust.alpha += 25;
		if (dust.alpha >= 255)
		{
			dust.active = false;
		}
		float duration = dust.alpha / 255f;
		if (duration > 0.33f)
		{
			dust.frame.Y = 10;
		}
		if (duration > 0.67f)
		{
			dust.frame.Y = 20;
		}
		return false;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		return new Color(1f, 1f, 1f, 1 - dust.alpha / 255f);
	}
}
