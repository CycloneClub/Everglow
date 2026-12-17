using Everglow.Yggdrasil.YggdrasilTown.Buffs.Pets;

namespace Everglow.Yggdrasil.YggdrasilTown.Projectiles.Pets;

public class BadrProj : ModProjectile
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.PetProjectiles;

	public const float LightingStrength = 0.65f;

	public Player Owner => Main.player[Projectile.owner];

	public ref float Time => ref Projectile.ai[0];

	/// <summary>
	/// Gets or sets the current animation state.
	/// </summary>
	public int AnimationState = 0;

	public override void SetStaticDefaults()
	{
		Main.projFrames[Projectile.type] = 21;
		Main.projPet[Projectile.type] = true;
		ProjectileID.Sets.LightPet[Projectile.type] = true;
	}

	public override void SetDefaults()
	{
		Projectile.width = Projectile.height = 48;
		Projectile.friendly = true;
		Projectile.netImportant = true;
		Projectile.penetrate = -1;
		Projectile.tileCollide = false;
	}

	public override void AI()
	{
		if (VerifyOwnerIsPresent())
		{
			return;
		}

		HandleFrames();
		HoverTowardsOwnersShoulder();

		// Look in the same direction as the projectile's owner.
		Projectile.spriteDirection = Owner.direction;

		// Emit light.
		Lighting.AddLight(Projectile.Center, new Vector3(1f, 0.8f, 0.4f) * LightingStrength);
		Time++;
	}

	public bool VerifyOwnerIsPresent()
	{
		// No logic should be run if the player is no longer active in the game.
		if (!Owner.active)
		{
			Projectile.Kill();
			return true;
		}

		if (Owner.HasBuff<BadrBuff>())
		{
			Projectile.timeLeft = 2;
		}

		return false;
	}

	public void HandleFrames()
	{
		if (AnimationState == 1)
		{
			Projectile.frameCounter++;
			Projectile.frame = Projectile.frameCounter / 4 % Main.projFrames[Projectile.type];
			if (Projectile.frameCounter / 4 >= Main.projFrames[Projectile.type])
			{
				AnimationState = 0;
			}
		}
		else
		{
			Projectile.frame = 0;
			Projectile.frameCounter = 0;
			if (Main.rand.NextBool(150))
			{
				AnimationState = 1;
			}
		}
	}

	public void HoverTowardsOwnersShoulder()
	{
		Vector2 destination = Owner.Center;
		destination.X -= Owner.direction * Owner.width * 1.5f;
		destination.Y -= Owner.height * 1.5f;

		// Hover in the air a little bit over time so that the pet doesn't seem static.
		destination.Y += (float)Math.Sin(MathHelper.TwoPi * Time / 100f) * 5f;

		Vector2 approachDestination = (destination - Projectile.Center - Projectile.velocity) * 0.05f;
		Projectile.velocity = Projectile.velocity * 0.85f + approachDestination * 0.15f;

		//Projectile.Center = Vector2.Lerp(Projectile.Center, destination, 0.125f);
		//if (Projectile.WithinRange(destination, 10f))
		//{
		//	Projectile.Center = destination;
		//}
		//else
		//{
		//	Projectile.Center += Projectile.DirectionTo(destination) * 4f;
		//}

		//Projectile.Center = destination;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		Texture2D tex = ModAsset.BadrProj.Value;
		Texture2D glow = ModAsset.BadrProj_Glow.Value;
		SpriteEffects spdDir = Projectile.spriteDirection == 1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally;
		Rectangle frame = new Rectangle(0, 48 * Projectile.frame, 48, 48);
		Main.spriteBatch.Draw(tex, Projectile.Center - Main.screenPosition, frame, lightColor, Projectile.rotation, frame.Size() / 2f, Projectile.scale, spdDir, 0f);
		Main.spriteBatch.Draw(glow, Projectile.Center - Main.screenPosition, frame, Color.White, Projectile.rotation, frame.Size() / 2f, Projectile.scale, spdDir, 0f);
		return false;
	}
}
