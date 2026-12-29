using Everglow.Yggdrasil.YggdrasilTown.Projectiles.Miscs;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Fishing.FishingRods;

public class TwilightRod : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Fishing;

	public override void SetDefaults()
	{
		Item.CloneDefaults(ItemID.WoodFishingPole);

		Item.value = Item.buyPrice(silver: 70);
		Item.rare = ItemRarityID.Blue;

		Item.fishingPole = 17;
		Item.shootSpeed = 12f;
		Item.shoot = ModContent.ProjectileType<TwilightRodBobber>();
	}

	public override void HoldItem(Player player)
	{
		player.accFishingLine = true;
	}

	public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
	{
		Projectile.NewProjectile(source, position, velocity, type, 0, 0f, player.whoAmI);
		return false;
	}

	public override void ModifyFishingLine(Projectile bobber, ref Vector2 lineOriginOffset, ref Color lineColor)
	{
		lineOriginOffset = new Vector2(36, -20);
		lineColor = TwilightRodBobber.FishingLineColor;
	}
}
