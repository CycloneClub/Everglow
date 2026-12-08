using Everglow.Commons.Graphics;
using Everglow.Commons.Templates.Weapons;
using Spine;

namespace Everglow.Yggdrasil.YggdrasilTown.Projectiles.Magic;

public class AmberMagicOrb : HandheldProjectile
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.MagicProjectiles;

	public override void SetDef()
	{
		Projectile.DamageType = DamageClass.Magic;
		DepartLength = 60;
		TextureRotation = 5 / 18f * MathHelper.Pi;
		Projectile.usesLocalNPCImmunity = true;
		Projectile.localNPCHitCooldown = 5;
		Projectile.ArmorPenetration = 45;
	}

	public override void AI()
	{
		HeldProjectileAI();
	}

	public float Power = 0f;

	public override void HeldProjectileAI()
	{
		Player player = Main.player[Projectile.owner];
		if (player.HeldItem.type != ModContent.ItemType<Items.Weapons.AmberMagicOrb>() || player.ItemTimeIsZero)
		{
			if (Projectile.timeLeft > 10)
			{
				Projectile.timeLeft = 10;
			}
			return;
		}
		player.heldProj = Projectile.whoAmI;
		ArmRootPos = player.MountedCenter + new Vector2(-4 * player.direction, -2 * player.gravDir);

		Vector2 mouseToPlayer = AimPosition - ArmRootPos;
		mouseToPlayer = mouseToPlayer.SafeNormalize(Vector2.UnitX * player.direction);
		Projectile.rotation = mouseToPlayer.ToRotation() + MathHelper.PiOver4;

		player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, (Projectile.rotation - MathF.PI * 0.25f) * player.gravDir - MathF.PI * 0.5f);
		DepartLength = 45;
		if (Projectile.timeLeft < 9)
		{
			DepartLength *= Projectile.timeLeft / 9f;
		}
		Projectile.Center = ArmRootPos + new Vector2(0, 1).RotatedBy(Projectile.rotation - Math.PI * 0.75) * DepartLength;
		if (player.controlUseItem)
		{
			Projectile.timeLeft = 10;
			Power = (float)Utils.Lerp(Power, 60, 0.5f);
		}
		else
		{
			Power = (float)Utils.Lerp(Power, 0, 0.5f);
		}
		player.direction = Projectile.Center.X < ArmRootPos.X ? -1 : 1;
	}

	public void ShootProj(Vector2 velocity)
	{
		for (int x = 0; x < 3; x++)
		{
			Vector2 v0 = velocity.RotatedBy(Main.rand.NextFloat(-0.35f, 0.35f)) * Main.rand.NextFloat(0.75f, 1.25f);
			Projectile.NewProjectileDirect(Projectile.GetSource_FromAI(), Projectile.Center, v0, ModContent.ProjectileType<AmberBall>(), Projectile.damage, Projectile.knockBack, Projectile.owner);
		}
	}

	public override bool PreDraw(ref Color lightColor)
	{
		Player player = Main.player[Projectile.owner];
		Texture2D tex = ModContent.Request<Texture2D>(Texture).Value;
		Rectangle frame_subProj = new Rectangle(0, 6, 8, 8);
		Rectangle frame_Core = new Rectangle(8, 8, 14, 14);
		float timeValue = (float)(Main.time * 0.09f) % MathHelper.PiOver4;
		for (int i = 0; i < 8; i++)
		{
			float rotation = i / 8f * MathHelper.TwoPi + timeValue;
			Vector2 pos = new Vector2(-16, 0).RotatedBy(rotation);
			if (i == 4)
			{
				Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition, frame_Core, Color.White, 0, frame_Core.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
				GradientColor colorG = new GradientColor();
				colorG.colorList.Add((new Color(1f, 1f, 1f, 1), 0f));
				colorG.colorList.Add((new Color(0.8f, 0.6f, 0.15f, 0.3f), 0.07f));
				colorG.colorList.Add((new Color(0.5f, 0.3f, 0f, 0.2f), 0.4f));
				colorG.colorList.Add((new Color(0.2f, 0.1f, 0f, 0.1f), 0.7f));
				colorG.colorList.Add((new Color(0f, 0f, 0f, 0f), 1f));
				if (player.itemTime < 16)
				{
					Texture2D swirl = Commons.ModAsset.RadioRing_sharp.Value;
					Texture2D swirlBlack = Commons.ModAsset.RadioRing_sharp_black.Value;
					float value = player.itemTime / 16f;
					Main.EntitySpriteDraw(swirlBlack, Projectile.Center - Main.screenPosition, null, Color.White * (1 - value), 0, swirlBlack.Size() / 2f, value * 0.5f, SpriteEffects.None, 0);
					Main.EntitySpriteDraw(swirl, Projectile.Center - Main.screenPosition, null, new Color(0.9f, 0.4f, 0, 0) * (1 - value), 0, swirl.Size() / 2f, value * 0.5f, SpriteEffects.None, 0);
				}
				if (player.itemTime < 4 && (!player.ItemTimeIsZero || Projectile.timeLeft >= 10))
				{
					Texture2D white = ModAsset.AmberMagicOrb_White.Value;
					float value = 1 - player.itemTime / 4f;
					Main.EntitySpriteDraw(white, Projectile.Center - Main.screenPosition, frame_Core, colorG.GetColor(1 - value), 0, frame_Core.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
				}
				if (player.itemTime >= player.itemTimeMax - 8)
				{
					Texture2D white = ModAsset.AmberMagicOrb_White.Value;
					float value = 1 - (player.itemTimeMax - player.itemTime) / 8f;
					Main.EntitySpriteDraw(white, Projectile.Center - Main.screenPosition, frame_Core, colorG.GetColor(1 - value), 0, frame_Core.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
				}
			}
			pos.Y *= 0.5f;
			pos = pos.RotatedBy(Projectile.rotation + MathHelper.PiOver4);
			pos *= 1 + 0.25f * MathF.Sin((float)Main.time * 0.03f);
			if (Projectile.timeLeft < 9)
			{
				pos *= Projectile.timeLeft / 9f;
			}
			Main.EntitySpriteDraw(tex, Projectile.Center - Main.screenPosition + pos, frame_subProj, lightColor, rotation, frame_subProj.Size() / 2f, Projectile.scale, SpriteEffects.None, 0);
		}


		if (Projectile.timeLeft < 5)
		{
			Texture2D star = Commons.ModAsset.StarSlash.Value;
			float value = 1 - Projectile.timeLeft / 5f;
			Main.EntitySpriteDraw(star, Projectile.Center - Main.screenPosition, null, new Color(0.9f, 0.4f, 0, 0) * value, 0, star.Size() / 2f, value * 0.75f, SpriteEffects.None, 0);
			Main.EntitySpriteDraw(star, Projectile.Center - Main.screenPosition, null, new Color(0.9f, 0.4f, 0, 0) * value, MathHelper.PiOver2, star.Size() / 2f, value * 0.75f, SpriteEffects.None, 0);
		}
		return false;
	}
}
