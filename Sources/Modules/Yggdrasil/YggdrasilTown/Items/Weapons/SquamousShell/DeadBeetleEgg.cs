using Everglow.Yggdrasil.YggdrasilTown.Projectiles.Summon;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Weapons.SquamousShell;

public class DeadBeetleEgg : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.SummonWeapons;

	public override void SetDefaults()
	{
		Item.width = 44;
		Item.height = 40;

		Item.DamageType = DamageClass.Summon;
		Item.damage = 28;
		Item.knockBack = 0.2f;
		Item.mana = 11;

		Item.useTime = Item.useAnimation = 26;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item117;
		Item.autoReuse = true;
		Item.noMelee = true;
		Item.noUseGraphic = true;
		Item.channel = true;

		Item.value = 11700;
		Item.rare = ItemRarityID.Green;

		Item.shoot = ModContent.ProjectileType<DeadBeetleEgg_Egg>();
		Item.shootSpeed = 0;
	}
}
