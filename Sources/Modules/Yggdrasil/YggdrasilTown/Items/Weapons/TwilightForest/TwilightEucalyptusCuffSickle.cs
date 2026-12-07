using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Weapons.TwilightForest;

public class TwilightEucalyptusCuffSickle : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.MeleeWeapons;

	public override void SetDefaults()
	{
		Item.width = 28;
		Item.height = 28;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.sellPrice(silver: 20);

		Item.DamageType = DamageClass.Melee;
		Item.damage = 22;
		Item.knockBack = 0.4f;
		Item.crit = 4;

		Item.useTime = Item.useAnimation = 12;
		Item.useStyle = ItemUseStyleID.Swing;
		Item.useTurn = true;
		Item.UseSound = SoundID.Item1;
		Item.autoReuse = true;
	}

	public override void AddRecipes()
	{
		Recipe recipe = CreateRecipe();
		recipe.AddIngredient<TwilightEucalyptusWood_Item>(15);
		recipe.AddIngredient<TwilightCrystal>(12);
		recipe.AddTile(TileID.Anvils);
		recipe.Register();
	}
}
