using Everglow.Yggdrasil.YggdrasilTown.Dusts;
using Everglow.Yggdrasil.YggdrasilTown.Tiles;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

public class JellyballTorch_Item : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Placeables;

	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 100;

		ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.ShimmerTorch;
		ItemID.Sets.SingleUseInGamepad[Type] = true;
		ItemID.Sets.Torches[Type] = true;
	}

	public override void SetDefaults()
	{
		Item.DefaultToTorch(ModContent.TileType<JellyballTorch>(), 0, false);
		Item.value = 50;
	}

	public override void HoldItem(Player player)
	{
		if (player.wet)
		{
			return;
		}

		Vector2 position = player.RotatedRelativePoint(new Vector2(player.itemLocation.X + 12f * player.direction + player.velocity.X, player.itemLocation.Y - 14f + player.velocity.Y), true);

		Lighting.AddLight(position, 0f, 0.4f, 1f);
	}

	public override bool ModifyItemDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, ref DrawData? coloredDrawData, ref DrawData? glowMaskDrawData)
	{
		Player player = drawInfo.drawPlayer;

		SpriteEffects spDir = drawInfo.itemEffect;
		var flameColor = new Color(1f, 1f, 1f, 0.6f);
		float value = TileUtils.GetFixedRandomNumber(player.whoAmI, 54) / 128f * MathHelper.TwoPi;
		value = MathF.Sin(value + (float)Main.time * 0.6f) * 0.1f + 1f;
		Vector2 scale = new Vector2(value, 1f / value);

		var drawData_1 = new DrawData(ModAsset.JellyballTorch_Item_Stick.Value, drawData.position, DrawData.nullRectangle, drawData.color, drawData.rotation, drawData.origin, drawData.scale, spDir, 0);
		drawInfo.DrawDataCache.Add(drawData_1);
		var drawData0 = new DrawData(ModAsset.JellyballTorch_Item_Flame.Value, drawData.position, new Rectangle(0, 36, 18, 18), Color.White, drawData.rotation, drawData.origin, scale, spDir, 0);
		drawInfo.DrawDataCache.Add(drawData0);
		var drawData1 = new DrawData(ModAsset.JellyballTorch_Item_Flame.Value, drawData.position, new Rectangle(0, 18, 18, 18), flameColor, drawData.rotation, drawData.origin, scale, spDir, 0);
		drawInfo.DrawDataCache.Add(drawData1);

		drawData.color = Color.Transparent;

		if (!Main.gamePaused)
		{
			if (Main.rand.NextBool(player.itemAnimation > 0 ? 7 : 30))
			{
				Dust dust = Dust.NewDustDirect(drawData.position + Main.screenPosition + (new Vector2(9, 9) + new Vector2(2 * player.direction, -2) - drawData.origin).RotatedBy(drawData.rotation) - new Vector2(5), 0, 0, ModContent.DustType<JellyballTorchDust>());
				dust.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
				dust.frame = new Rectangle(Main.rand.Next(3) * 10, 0, 10, 10);
				dust.alpha = 0;
				dust.scale = Main.rand.NextFloat(0.95f, 2.25f);
			}
		}
		return base.ModifyItemDraw(ref drawInfo, ref drawData, ref coloredDrawData, ref glowMaskDrawData);
	}

	public override void PostUpdate()
	{
		Lighting.AddLight(Item.Center, 0.7f, 0.6f, 0.1f);
	}

	public class JellyballTorchItemFlameLayer : PlayerDrawLayer
	{
		public override Position GetDefaultPosition() => new AfterParent(PlayerDrawLayers.ArmOverItem);

		public override bool GetDefaultVisibility(PlayerDrawSet drawInfo) =>
			drawInfo.heldItem.type == ModContent.ItemType<JellyballTorch_Item>() && !drawInfo.drawPlayer.dead && !drawInfo.drawPlayer.wet;

		public override void Draw(ref PlayerDrawSet drawInfo)
		{
		}
	}

	public override void AddRecipes()
	{
		CreateRecipe(25)
			.AddIngredient(ModContent.ItemType<JellyBallCube>(), 1)
			.AddIngredient(ItemID.Torch, 25)
			.Register();
	}
}
