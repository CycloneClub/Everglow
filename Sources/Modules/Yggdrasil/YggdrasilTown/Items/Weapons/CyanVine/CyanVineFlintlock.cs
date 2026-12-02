using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;
using Everglow.Yggdrasil.YggdrasilTown.Projectiles.Ranged;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Weapons.CyanVine;

public class CyanVineFlintlock : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.RangedWeapons;

	public override void SetDefaults()
	{
		Item.width = 68;
		Item.height = 26;
		Item.rare = ItemRarityID.Blue;
		Item.value = 2500;
		Item.useTime = 28;
		Item.useAnimation = 28;
		Item.damage = 30;
		Item.DamageType = DamageClass.Ranged;
		Item.useStyle = ItemUseStyleID.Shoot;
		Item.UseSound = SoundID.Item11;
		Item.autoReuse = true;
		Item.knockBack = 2f;
		Item.useAmmo = ModContent.ItemType<LampFruit>();
		Item.shoot = ModContent.ProjectileType<LampFruitCurrent>();
		Item.noMelee = true;
		Item.shootSpeed = 45f;
	}

	// 33%概率不消耗弹药
	public override void OnConsumeAmmo(Item ammo, Player player)
	{
		if (Main.rand.NextBool(3))
		{
			ammo.stack++;
		}
	}

	public override Vector2? HoldoutOffset()
	{
		return new Vector2(-24f, 0);
	}

	public override void AddRecipes()
	{
		Recipe recipe = CreateRecipe();
		recipe.AddIngredient<CyanVineBar>(12);
		recipe.AddIngredient<LampWood_Wood>(20);
		recipe.AddIngredient<LampFruit>(25);
		recipe.AddTile(TileID.Anvils);
		recipe.Register();
	}
}
