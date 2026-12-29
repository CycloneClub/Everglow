using Everglow.Commons.Graphics;
using Everglow.Commons.Mechanics.Cooldown;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Localization;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Accessories;

public class AnemoShell : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Accessories;

	public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(30);

	public override void SetDefaults()
	{
		Item.DefaultToAccessory(28, 22);
		Item.SetShopValues(ItemRarityColor.Green2, Item.buyPrice(silver: 5600));
	}

	public override void UpdateAccessory(Player player, bool hideVisual)
	{
		AnemoPlayer p = player.GetModPlayer<AnemoPlayer>();
		p.AnemoEquipped = true;
		p.Shell = Item;
	}

	public override void PostDrawInInventory(SpriteBatch spriteBatch, Vector2 position, Rectangle frame, Color drawColor, Color itemColor, Vector2 origin, float scale)
	{
		Player player = Main.LocalPlayer;
		if (!player.armor.Contains(Item))
		{
			return;
		}
		AnemoPlayer p = player.GetModPlayer<AnemoPlayer>();
		int cooldown = player.GetCooldown(AnemoShellCooldown.ID)?.timeLeft ?? 0;
		if (cooldown != 0)
		{
			ValueBarHelper.DrawValueBar(spriteBatch, position + new Vector2(0, 16), 1 - cooldown / (float)p.ProtectionCooldown, new Color(122, 226, 204), new Color(122, 226, 204));
		}
	}
}

public class AnemoShellCooldown : CooldownBase
{
	public static new string ID => nameof(AnemoShellCooldown);

	public override string TypeID => ID;

	public override bool AutomaticTick => false;

	public override bool PersistentCooldown => true;

	public override bool CooldownNoSave => true;

	public override bool IsVisible => false;

	public override Texture2D Texture => ModAsset.AnemoShell.Value;
}

public class AnemoPlayer : ModPlayer
{
	private Vertex2D[] shellVertices;
	private Vertex2D[] outlineVertices;

	public bool AnemoEquipped = false;
	public Item Shell = null;

	public bool InEffect = false;
	public bool InProtection = false;

	public int EffectStartCounter = 0;
	public int ProtectionCounter = 0;
	public int EffectDuration = 5;
	public int ProtectionDuration = 12;
	public int ProtectionEndDuration = 32;
	public int ProtectionEaseoutDuration = 16;
	public int ProtectionCooldown = 1800;
	public int Radius = 24;

	public Vector2 CollidePosition = new(0, 0);
	public bool NeedDraw = false;

	// 气囊直径48，这些数表示对应帧时气囊顶部变瘪的像素数
	public int[] ProtectionAnimation =
		[0, 0, 1, 1, 2, 3, 5, 7, 10, 14, 18, 22, 27];

	public float[] AnimationTopRatio =
		[.5f, .6f, .64f, .68f, .7f, .72f, .75f, .77f, .78f, .80f, .81f, .81f, .81f, .80f, .78f, .77f, .75f, .72f, .7f, .68f, .64f, .6f, .5f];

	public float[] AnimationBottomRatio =
		[.5f, .4f, .35f, .3f, .25f, .21f, .18f, .15f, .12f, .08f, .05f, .05f, .05f, .08f, .12f, .15f, .18f, .21f, .25f, .3f, .35f, .4f, .5f];

	// 变瘪后横向拉伸比例
	public float[] AnimationStretch =
		[1f, 1f, 1f, 1f, 1.01f, 1.01f, 1.02f, 1.02f, 1.03f, 1.03f, 1.04f, 1.05f, 1.06f, 1.07f, 1.08f, 1.09f, 1.09f, 1.1f, 1.1f, 1.11f, 1.11f, 1.12f, 1.12f, 1.12f, 1.12f];

	public override void ResetEffects()
	{
		AnemoEquipped = false;
		Shell = null;
		Player.TickCooldown(AnemoShellCooldown.ID);
	}

	public int CheckGroundDistance()
	{
		for (int h = 0; h < 7; h++)
		{
			for (int i = -1; i <= 1; i++)
			{
				int offset = 16 * i;
				Vector2 pos = Player.Center + new Vector2(offset, h * 16 * Player.gravDir + 24);
				Point bottomPos = pos.ToTileCoordinates();
				bottomPos.X = Math.Clamp(bottomPos.X, 20, Main.maxTilesX - 20);
				bottomPos.Y = Math.Clamp(bottomPos.Y, 20, Main.maxTilesY - 20);
				if (TileUtils.PlatformCollision(pos) || ((Player.waterWalk || Player.waterWalk2) && Main.tile[bottomPos].LiquidAmount > 0 && !Player.wet))
				{
					return h;
				}
			}
		}
		return 999;
	}

	public void ResetStatus()
	{
		EffectStartCounter = 0;
		ProtectionCounter = 0;
		InEffect = false;
		InProtection = false;
	}

	public override void PreUpdate()
	{
		if (Player.noFallDmg || !AnemoEquipped)
		{
			return;
		}

		NeedDraw = true;

		// 气囊弹出动画
		if (InProtection)
		{
			if (ProtectionCounter < ProtectionDuration + ProtectionEndDuration + ProtectionEaseoutDuration)
			{
				ProtectionCounter++;
			}
			else
			{
				ResetStatus();
			}
			return;
		}

		if (Player.HasCooldown<AnemoShellCooldown>())
		{
			return;
		}
		float fallDistance = (float)(Player.position.Y / 16f) - Player.fallStart;
		float fallDmgThreshold = 25 + Player.extraFall;
		bool hasDamage = fallDistance * Player.gravDir > fallDmgThreshold;

		int distance = CheckGroundDistance();
		if (distance > 10 || (!hasDamage && !InProtection))
		{
			EffectStartCounter--;
		}
		if (EffectStartCounter < 0)
		{
			ResetStatus();
			return;
		}

		if (!hasDamage)
		{
			return;
		}

		float dmg = 10f * (fallDistance - fallDmgThreshold);
		if (dmg <= 5)
		{
			return;
		}

		if (distance < 10)
		{
			InEffect = true;
		}

		// 根据最大下落速度，在对应高度以内触发保护效果
		if (InEffect && distance < Player.maxFallSpeed / 8f)
		{
			InProtection = true;
			Player.AddCooldown(AnemoShellCooldown.ID, ProtectionCooldown);
			Player.fallStart = (int)(Player.position.Y / 16);
			Player.fallStart2 = (int)(Player.position.Y / 16);
			Player.velocity.Y = -6;

			CollidePosition = Player.Center + new Vector2(0, distance * 16 * Player.gravDir + 24);
			SoundEngine.PlaySound(SoundID.DoubleJump with { Volume = 0.7f, Pitch = -0.15f }, CollidePosition);
			Rectangle hitbox = Player.Hitbox;
			hitbox.Y += 80;
			CombatText.NewText(hitbox, new Color(0.4f, 1f, 0.8f, 1f), "POP!", true);

			// 烟雾效果
			AnemoShell_Smog aSmog = new AnemoShell_Smog()
			{
				Active = true,
				Visible = true,
				Timer = 0,
				TimeMax = 48,
				Center = CollidePosition,
			};
			Ins.VFXManager.Add(aSmog);
		}

		// 接近地面时从底部跳出的动画
		if (distance < 10 && EffectStartCounter < EffectDuration)
		{
			EffectStartCounter++;
		}
	}

	public override void DrawEffects(PlayerDrawSet drawInfo, ref float r, ref float g, ref float b, ref float a, ref bool fullBright)
	{
		if (Main.dedServ || !InEffect)
		{
			return;
		}
		if (!NeedDraw && !Main.gamePaused)
		{
			return;
		}

		NeedDraw = false;
		Texture2D texture = ModAsset.AnemoShell.Value;
		Color light = Lighting.GetColor(new Point((int)CollidePosition.X / 16, (int)CollidePosition.Y / 16));
		float lr = (float)light.R / 255;
		float lg = (float)light.G / 255;
		float lb = (float)light.B / 255;
		float la = (float)light.A / 255;

		if (InProtection)
		{
			if (ProtectionCounter > ProtectionDuration + ProtectionEndDuration)
			{
				float progress = (float)(ProtectionCounter - ProtectionDuration - ProtectionEndDuration) / ProtectionEaseoutDuration;
				byte alpha = (byte)((1 - progress) * 255);

				Color color = new((byte)(alpha * lr), (byte)(alpha * lg), (byte)(alpha * lb), (byte)(alpha * la));

				Main.spriteBatch.Draw(texture, CollidePosition - new Vector2(14, 12) - Main.screenPosition, color);

				return;
			}
			Main.spriteBatch.Draw(texture, CollidePosition - new Vector2(14, 12) - Main.screenPosition, light);
			DrawShell(light);
		}
		else
		{
			float startProgress = (float)EffectStartCounter / EffectDuration;
			Vector2 accessoryPos = Player.Center + new Vector2(0, (int)(startProgress * 24));
			Main.spriteBatch.Draw(texture, accessoryPos - new Vector2(14, 0) - Main.screenPosition, light);
		}
	}

	private void DrawShell(Color light)
	{
		if (ProtectionCounter >= ProtectionDuration + ProtectionEndDuration)
		{
			return;
		}

		bool retracting = ProtectionCounter >= ProtectionDuration;
		float progress = retracting
			? (ProtectionCounter - ProtectionDuration) / (float)ProtectionEndDuration
			: ProtectionCounter / (float)ProtectionDuration;
		float stretch = retracting ? AnimationStretch[^1] : AnimationStretch[ProtectionCounter];
		float offset = retracting ? ProtectionAnimation[^1] : ProtectionAnimation[ProtectionCounter];
		float shrink = retracting ? progress : 0;
		float shade = 0.5f + (retracting ? 0.2f : progress * 0.2f);
		byte cyan = (byte)(255 - 100 * MathF.Max(0, progress - 0.4f));
		Color tint = retracting ? new Color(110, 255, 150) : new Color((byte)(255 - 200 * progress), cyan, cyan);
		Color color = new(tint.ToVector4() * light.ToVector4());

		int last = AnimationTopRatio.Length - 1;
		shellVertices ??= new Vertex2D[last * 2];
		var basePos = new Vector2(30 - Radius * stretch, 30);
		var left = basePos + new Vector2(0, offset * AnimationTopRatio[0]);
		var right = basePos + new Vector2(Radius * 2 * stretch, offset * AnimationTopRatio[^1]);
		left = Vector2.Lerp(left, new Vector2(33, 72), shrink);

		// 回缩时左端会越过接触点，保留原先画布底边的限制。
		left.Y = Math.Min(left.Y, 60);
		shellVertices[0] = new Vertex2D(left, color, new Vector3(0.25f, 0.5f, 0));
		shellVertices[^1] = new Vertex2D(Vector2.Lerp(right, new Vector2(33, 48), shrink), color, new Vector3(0.75f, 0.5f, 0));
		float v = (retracting ? 1 : progress * progress) * 0.25f;
		for (int i = 1; i < last; i++)
		{
			float x = (i - last / 2) / (float)(last / 2);
			float n = MathF.Sqrt(1 - x * x);
			float px = (float)i / last * stretch;
			var top = basePos + new Vector2(px * Radius * 2, -n * Radius + offset * AnimationTopRatio[i]);
			var bottom = basePos + new Vector2(px * Radius * 2, n * Radius + offset * AnimationBottomRatio[i]);
			float u = retracting ? 0.25f + px / 2 : 0.5f - px * v;
			shellVertices[i * 2 - 1] = new Vertex2D(Vector2.Lerp(top, new Vector2(30 + x * 3, 48 + n * 4), shrink), color, new Vector3(u, 0.5f + n * v, 0));
			shellVertices[i * 2] = new Vertex2D(Vector2.Lerp(bottom, new Vector2(30 + x * 3, 48 - n * 4), shrink), color, new Vector3(u, 0.5f - n * v, 0));
		}

		// 三角带交替记录上下边缘，沿下缘正向、上缘反向绕一圈。
		Vector2 ContourPoint(int i) => shellVertices[i < last ? i * 2 : (shellVertices.Length - i) * 2 - 1].position;

		// 原先的轮廓放大两倍后宽约 2 像素。
		var edge = new Vector3(shade, shade, 1);
		outlineVertices ??= new Vertex2D[(shellVertices.Length + 1) * 2];
		for (int i = 0; i < shellVertices.Length; i++)
		{
			var previous = ContourPoint(i == 0 ? shellVertices.Length - 1 : i - 1);
			var next = ContourPoint((i + 1) % shellVertices.Length);
			var delta = next - previous;
			var normal = new Vector2(-delta.Y, delta.X) / MathF.Max(delta.Length(), 0.001f);
			var point = ContourPoint(i);
			var a = point - normal;
			var b = point + normal;
			a.Y = MathF.Min(a.Y, 60);
			b.Y = MathF.Min(b.Y, 60);
			outlineVertices[2 * i] = new Vertex2D(a, color, edge);
			outlineVertices[2 * i + 1] = new Vertex2D(b, color, edge);
		}
		outlineVertices[^2] = outlineVertices[0];
		outlineVertices[^1] = outlineVertices[1];

		var spriteBatch = Main.spriteBatch;
		var state = spriteBatch.GetState().Value;
		var gd = spriteBatch.GraphicsDevice;
		var effect = Commons.ModAsset.Shader2D.Value;
		var gradient = Commons.ModAsset.Point.Value;
		var origin = CollidePosition - Main.screenPosition - new Vector2(30, 60);
		var viewport = gd.Viewport;
		var projection = Matrix.CreateOrthographicOffCenter(0, viewport.Width, viewport.Height, 0, 0, 1);
		var translation = Matrix.CreateTranslation((int)origin.X, (int)origin.Y, 0);

		spriteBatch.End();
		try
		{
			gd.BlendState = BlendState.AlphaBlend;
			gd.DepthStencilState = DepthStencilState.None;
			gd.RasterizerState = RasterizerState.CullNone;
			effect.Parameters["uTransform"].SetValue(translation * state.TransformMatrix * projection);
			effect.CurrentTechnique.Passes[0].Apply();
			gd.Textures[0] = gradient;
			gd.SamplerStates[0] = SamplerState.PointWrap;
			gd.DrawUserPrimitives(PrimitiveType.TriangleStrip, shellVertices, 0, shellVertices.Length - 2);
			gd.DrawUserPrimitives(PrimitiveType.TriangleStrip, outlineVertices, 0, outlineVertices.Length - 2);
		}
		finally
		{
			spriteBatch.Begin(state);
		}
	}
}
