using Terraria.Audio;

namespace Everglow.Myth.TheTusk.Items.Weapons;

public class ToothSpear : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.MeleeWeapons;

	public override void SetDefaults()
	{
		Item.rare = ItemRarityID.Orange;
		Item.value = 5381;

		Item.useStyle = ItemUseStyleID.Shoot;
		Item.useAnimation = 28;
		Item.useTime = 28;
		Item.UseSound = SoundID.Item71;
		Item.autoReuse = true;

		Item.damage = 28;
		Item.crit = 12;
		Item.knockBack = 6.5f;
		Item.noUseGraphic = true;
		Item.DamageType = DamageClass.Melee;
		Item.noMelee = true;

		Item.shootSpeed = 3.7f;
		Item.shoot = ModContent.ProjectileType<Projectiles.Weapon.ToothSpear_Proj>();
	}

	public override bool? UseItem(Player player)
	{
		if (!Main.dedServ)
		{
			SoundEngine.PlaySound(Item.UseSound, player.Center);
		}

		return null;
	}
}
