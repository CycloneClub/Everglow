using Everglow.Yggdrasil.YggdrasilTown.Dusts;

namespace Everglow.Yggdrasil.YggdrasilTown.Projectiles.Miscs;

public class JellyBallDashBubble_Proj : ModProjectile
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.MiscsProjectiles;

	public override void SetDefaults()
	{
		Projectile.aiStyle = -1;
		Projectile.friendly = false;
		Projectile.hostile = false;
		Projectile.tileCollide = true;
		Projectile.ignoreWater = false;
		Projectile.timeLeft = 36;
		Projectile.width = 30;
		Projectile.height = 30;
		Projectile.penetrate = -1;
	}

	public override void AI()
	{
		Player player = Main.player[Projectile.owner];
		if (Projectile.timeLeft > 9)
		{
			player.Center = Projectile.Center;
		}
		else
		{
			Projectile.velocity *= 0;
		}
		Lighting.AddLight(Projectile.Center, new Vector3(0f, 0.2f, 1f));
		Dust d = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<JellyBallDashBubbleDust>());
		d.scale *= 2f;
	}

	public override bool OnTileCollide(Vector2 oldVelocity)
	{
		if (Projectile.timeLeft > 15)
		{
			Projectile.timeLeft = 15;
			Projectile.velocity *= 0;
		}
		return false;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
		Texture2D glow = ModAsset.JellyBallDashBubble_Proj_glow.Value;
		Rectangle frame = new Rectangle(0, 0, 58, 58);
		if (Projectile.timeLeft < 15)
		{
			int frameIndex = (int)((15 - Projectile.timeLeft) / 3f) + 1;
			frame = new Rectangle(0, frameIndex * 58, 58, 58);
		}
		Vector2 scale = new Vector2(MathF.Sin(Projectile.timeLeft * 0.3f) * 0.25f + 1, 1f) * Projectile.scale;
		Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition, frame, lightColor * 0.8f, Projectile.rotation, frame.Size() / 2f, scale, SpriteEffects.None, 0);
		Main.EntitySpriteDraw(glow, Projectile.Center - Main.screenPosition, frame, new Color(1f, 1f, 1f, 0.5f), Projectile.rotation, frame.Size() / 2f, scale, SpriteEffects.None, 0);
		return false;
	}
}
