namespace Everglow.Yggdrasil.YggdrasilTown.Dusts;

public class TinyJellyball : ModDust
{
	public override bool Update(Dust dust)
	{
		float uniqueValue = MathF.Sin(dust.GetHashCode()) * MathHelper.TwoPi;
		float timeValue = (float)Main.time * (0.06f + 0.02f * MathF.Cos(uniqueValue));
		dust.velocity = new Vector2(0.5f * MathF.Sin(uniqueValue + timeValue), 1f * MathF.Sin(uniqueValue + timeValue * 3f)) * dust.scale;
		dust.velocity.Y -= 0.5f;
		Vector2 acclerate = new Vector2(0.5f * MathF.Cos(uniqueValue + timeValue), 3f * MathF.Cos(uniqueValue + timeValue * 3f)) * dust.scale;
		float cosineAngle = Vector2.Dot(dust.velocity.NormalizeSafe(), acclerate.NormalizeSafe());
		if (cosineAngle > 0.5f)
		{
			dust.frame = new Rectangle(dust.frame.X, 20, 10, 10);
		}
		else if (cosineAngle < -0.5f)
		{
			dust.frame = new Rectangle(dust.frame.X, 0, 10, 10);
		}
		else
		{
			dust.frame = new Rectangle(dust.frame.X, 10, 10, 10);
		}

		float glowValue = MathF.Pow(MathF.Sin(dust.alpha / 255f * MathHelper.Pi), 10f) * 3f;
		if (glowValue > 2.86f)
		{
			Lighting.AddLight(dust.position, new Vector3(0.2f, 0.4f, 1f) * dust.scale / 9f * (glowValue - 1f));
		}
		if (glowValue > 2.95f)
		{
			dust.frame = new Rectangle(20, dust.frame.Y, 10, 10);
		}
		else if (glowValue > 0.5f)
		{
			dust.frame = new Rectangle(10, dust.frame.Y, 10, 10);
		}
		else
		{
			dust.frame = new Rectangle(0, dust.frame.Y, 10, 10);
		}
		dust.position += dust.velocity;
		dust.alpha--;
		dust.rotation = dust.velocity.X * 0.15f;
		if (dust.alpha < 0)
		{
			dust.active = false;
		}
		return false;
	}

	public override Color? GetAlpha(Dust dust, Color lightColor)
	{
		if (dust.frame.X >= 20)
		{
			return Color.White * 0.75f;
		}
		if (dust.frame.X >= 10)
		{
			return lightColor * 0.75f * MathF.Pow(MathF.Sin(dust.alpha / 255f * MathHelper.Pi), 0.5f);
		}
		return lightColor * 0.5f * MathF.Pow(MathF.Sin(dust.alpha / 255f * MathHelper.Pi), 0.5f);
	}
}
