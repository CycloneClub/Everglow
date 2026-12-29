using Everglow.Commons.Mechanics;
using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.YggdrasilTown.Cooldowns;
using Everglow.Yggdrasil.YggdrasilTown.Projectiles.Miscs;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.Localization;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Accessories;

public class JellyBallDashBubble : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Accessories;

	public const int ItemFrames = 3;

	private const string DashKeyPlaceholder = "<DASH_KEY>";

	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(DashKeyPlaceholder, JellyBallDashBubblePlayer.SkillCooldown / 60f);

	public override void SetStaticDefaults()
	{
		Main.RegisterItemAnimation(Item.type, new DrawAnimationVertical(8, ItemFrames));
	}

	public override void SetDefaults()
	{
		Item.accessory = true;
		Item.width = 30;
		Item.height = 35;

		Item.rare = ItemRarityID.Orange;
		Item.value = Item.buyPrice(platinum: 0, gold: 2);
	}

	public override void ModifyTooltips(List<TooltipLine> tooltips)
	{
		var dashKey = EverglowKeyBinds.AccessoryDashKey;
		string keyHint = dashKey?.DisplayName.Value ?? string.Empty;
		if (!Main.dedServ && dashKey != null && PlayerInput.CurrentProfile != null)
		{
			var assignedKeys = dashKey.GetAssignedKeys(PlayerInput.UsingGamepad ? InputMode.XBoxGamepad : InputMode.Keyboard);
			if (assignedKeys.Count > 0)
			{
				keyHint = string.Join(" / ", assignedKeys);
			}
		}

		foreach (var line in tooltips)
		{
			if (line.Mod == "Terraria" && line.Name.StartsWith("Tooltip", StringComparison.Ordinal))
			{
				line.Text = line.Text.Replace(DashKeyPlaceholder, keyHint);
			}
		}
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		player.GetModPlayer<YggdrasilPlayer>().JellyBallDashBubble_Equipped = true;
	}

	public override bool PreDrawInWorld(SpriteBatch spriteBatch, Color lightColor, Color alphaColor, ref float rotation, ref float scale, int whoAmI)
	{
		Texture2D texture = ModContent.Request<Texture2D>(Texture).Value;
		var frame = texture.Frame(verticalFrames: ItemFrames, frameY: ((int)Main.timeForVisualEffects / 5) % ItemFrames);
		spriteBatch.Draw(texture, Item.Center - Main.screenPosition, frame, lightColor, 0, new Vector2(texture.Width, texture.Height / ItemFrames) / 2, 1f, SpriteEffects.None, 0);

		return false;
	}

	public class JellyBallDashBubblePlayer : ModPlayer
	{
		public const int SkillCooldown = 300;

		public bool JellyBallDashBubbleEnable { get; set; }

		public int JellyBallDashTimer = 0;

		public override void ResetEffects()
		{
			if (JellyBallDashBubbleEnable)
			{
				JellyBallDashBubbleEnable = false;
				JellyBallDashTimer = 36;
				Vector2 vel = Vector2.zeroVector;
				if (Player.controlUp)
				{
					vel += new Vector2(0, -1);
				}
				if (Player.controlDown)
				{
					vel += new Vector2(0, 1);
				}
				if (Player.controlLeft)
				{
					vel += new Vector2(-1, 0);
				}
				if (Player.controlRight)
				{
					vel += new Vector2(1, 0);
				}
				if (vel == Vector2.zeroVector)
				{
					vel = new Vector2(Player.direction, 0);
				}
				vel *= 12;
				Projectile p = Projectile.NewProjectileDirect(Player.GetSource_FromThis(), Player.Center, vel, ModContent.ProjectileType<JellyBallDashBubble_Proj>(), 0, 0, Player.whoAmI);
				p.rotation = vel.ToRotation() + MathHelper.PiOver2;
				Player.AddCooldown(JellyBallDashBubbleCooldown.ID, SkillCooldown);
			}
			if (JellyBallDashTimer > 0)
			{
				JellyBallDashTimer--;
				Player.noFallDmg = true;
			}
			base.ResetEffects();
		}

		public override void ModifyHurt(ref Player.HurtModifiers modifiers)
		{
			if (JellyBallDashTimer > 0)
			{
				modifiers.Cancel();
			}
			base.ModifyHurt(ref modifiers);
		}

		public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
		{
			if (JellyBallDashTimer > 9)
			{
				r = g = b = a = 0;
			}
			base.DrawEffects(drawInfo, ref r, ref g, ref b, ref a, ref fullBright);
		}
	}
}
