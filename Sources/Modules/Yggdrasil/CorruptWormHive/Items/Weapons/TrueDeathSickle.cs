using Everglow.Yggdrasil.CorruptWormHive.Projectiles.Melee.TrueDeathSickle;

namespace Everglow.Yggdrasil.CorruptWormHive.Items.Weapons;

public class TrueDeathSickle : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.MeleeWeapons;

	public override void SetDefaults()
	{
		Item.useStyle = ItemUseStyleID.Swing;
		Item.width = 116;
		Item.height = 140;
		Item.useAnimation = 25;
		Item.useTime = 25;

		Item.knockBack = 2.5f;
		Item.damage = 480;
		Item.rare = ItemRarityID.Purple;

		Item.DamageType = DamageClass.Melee;
		Item.noMelee = true;
		Item.noUseGraphic = true;

		Item.value = Item.sellPrice(gold: 1);
	}

	public override bool CanUseItem(Player player)
	{
		if (base.CanUseItem(player))
		{
			if (Main.myPlayer == player.whoAmI && player.itemTime == 0 && player.itemAnimation == 0 && player.ownedProjectileCounts[ModContent.ProjectileType<TrueDeathSickleManager>()] + player.ownedProjectileCounts[ModContent.ProjectileType<TrueDeathSickle_RightClick>()] + player.ownedProjectileCounts[ModContent.ProjectileType<TrueDeathSickle_Blade>()] <= 0)
			{
				if (player.altFunctionUse != 2)
				{
					player.itemTime = (int)(Item.useTime / player.GetWeaponAttackSpeed(Item));
					player.itemAnimation = (int)(Item.useAnimation / player.GetWeaponAttackSpeed(Item));
					Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero, ModContent.ProjectileType<TrueDeathSickleManager>(), player.GetWeaponDamage(Item), player.GetWeaponKnockback(Item), player.whoAmI);
				}
				else// 右键
				{
					player.itemTime = (int)(Item.useTime / player.GetWeaponAttackSpeed(Item));
					player.itemAnimation = (int)(Item.useAnimation / player.GetWeaponAttackSpeed(Item));
					if (Main.MouseWorld.X > player.Center.X)
					{
						player.direction = 1;
					}
					else
					{
						player.direction = -1;
					}
					Projectile.NewProjectile(player.GetSource_ItemUse(Item), player.Center, Vector2.Zero, ModContent.ProjectileType<TrueDeathSickle_RightClick>(), player.GetWeaponDamage(Item), player.GetWeaponKnockback(Item), player.whoAmI, 250, 0, 0.5f * player.direction);
				}
			}
			return false;
		}
		return base.CanUseItem(player);
	}

	public override bool AltFunctionUse(Player player)
	{
		return true;
	}
}
