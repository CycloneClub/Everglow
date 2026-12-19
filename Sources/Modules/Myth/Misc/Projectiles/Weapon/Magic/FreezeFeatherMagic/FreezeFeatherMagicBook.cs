using Everglow.SpellAndSkull.Projectiles;

namespace Everglow.Myth.Misc.Projectiles.Weapon.Magic.FreezeFeatherMagic;

internal class FreezeFeatherMagicBook : MagicBookProjectile
{
	public override string Texture => ModAsset.FreezeFeatherMagic_Mod;

	public override void SetDef()
	{
		ProjType = ModContent.ProjectileType<FreezeFeather>();
		DustType = ModContent.DustType<Dusts.FreezeFeather>();
		ItemType = ModContent.ItemType<Items.Weapons.FreezeFeatherMagic>();
		MulStartPosByVelocity = 2f;
		UseGlow = true;

		FrontTexture = ModAsset.FreezeFeatherMagic_Book.Value;
		PaperTexture = ModAsset.FireFeatherMagic_Paper.Value;
		GlowTexture = ModAsset.FreezeFeatherMagic.Value;
		effectColor = new Color(95, 100, 125, 100);
		TexCoordTop = new Vector2(25, 0);
		TexCoordLeft = new Vector2(1, 24);
		TexCoordDown = new Vector2(32, 32);
		TexCoordRight = new Vector2(57, 10);
	}

	public override void AI()
	{
		Player player = Main.player[Projectile.owner];
		Projectile.Center = Projectile.Center * 0.7f + (player.Center + new Vector2(player.direction * 22, 12 * player.gravDir * (float)(0.2 + Math.Sin(Main.timeForVisualEffects / 18d) / 2d))) * 0.3f; // 书跟着玩家飞
		Projectile.spriteDirection = player.direction;
		Projectile.velocity *= 0;
		if (player.itemTime > 0 && player.HeldItem.type == ItemType && player.active && !player.dead)// 检测手持物品
		{
			Projectile.timeLeft = player.itemTime + 60;
			if (timer < 30)
			{
				timer++;
			}
		}
		else
		{
			timer--;
			if (timer < 0)
			{
				Projectile.Kill();
			}
		}
		Player.CompositeArmStretchAmount PCAS = Player.CompositeArmStretchAmount.Full; // 玩家动作

		player.SetCompositeArmFront(true, PCAS, (float)(-Math.Sin(Main.timeForVisualEffects / 18d) * 0.6 + 1.2) * -player.direction);
		Vector2 vTOMouse = Main.MouseWorld - player.Center;
		player.SetCompositeArmBack(true, PCAS, (float)(Math.Atan2(vTOMouse.Y, vTOMouse.X) - Math.PI / 2d));
		Projectile.rotation = player.fullRotation;
		SpecialAI();
		if (ProjType == -1)
		{
			return;
		}

		if (Projectile.owner == Main.myPlayer && player.itemTime == Math.Max(1, player.itemTimeMax - 2) && player.HeldItem.type == ItemType)
		{
			int damage = (int)(player.GetWeaponDamage(player.HeldItem) * MulDamage);
			float knockback = player.GetWeaponKnockback(player.HeldItem);
			for (int x = 0; x < 4; x++)
			{
				var p2 = Projectile.NewProjectileDirect(player.GetSource_ItemUse(player.HeldItem), Projectile.Center + new Vector2(0, -4) + new Vector2(0, Main.rand.NextFloat(50f)).RotateRandom(6.283) + Vector2.Normalize(vTOMouse) * 12, Vector2.Zero, ModContent.ProjectileType<FreezeShoot>(), damage, knockback, player.whoAmI, Main.rand.NextFloat(0.5f, 2.5f), 0, player.HeldItem.shootSpeed);
				p2.timeLeft = Main.rand.Next(200, 300);
			}
		}
	}
}
