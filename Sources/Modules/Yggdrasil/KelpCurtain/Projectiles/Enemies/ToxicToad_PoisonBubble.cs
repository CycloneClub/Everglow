using Everglow.Commons.DataStructures;
using Everglow.Yggdrasil.KelpCurtain.Dusts;
using Everglow.Yggdrasil.KelpCurtain.VFXs;
using Everglow.Yggdrasil.KelpCurtain.VFXs.Enemies;

namespace Everglow.Yggdrasil.KelpCurtain.Projectiles.Enemies;

/// <summary>
/// 剧毒蟾蜍's 毒泡泡（poison bubble）- the amphibious ambusher's only attack
/// (behavior block GjwedzoyPouXssx66zpcBbo5nWd: 通过发射毒泡泡攻击).
/// <para>
/// Spawned by <c>ToxicToad</c> from <c>NPC.GetSource_FromAI()</c> inside
/// <c>Main.netMode != NetmodeID.MultiplayerClient</c>, so the damage credit belongs to the creature and
/// the bubble is never duplicated per client (D-55). No approved artwork exists for this attack, so it
/// requests only the existing shared fallback texture instead of creating placeholder art (D-48/D-51).
/// </para>
/// </summary>
public class ToxicToad_PoisonBubble : ModProjectile
{
	/// <summary>毒泡泡: a light bubble rather than a bullet, so its drop is gentle (D-54 default).</summary>
	private const float Gravity = 0.06f;

	/// <summary>The bubble's terminal fall speed, in pixels per tick (D-54 default).</summary>
	private const float MaxFallSpeed = 3f;

	/// <summary>
	/// 不论何种方式都会有75%概率造成10秒中毒: 10 s = 600 ticks. The design's 75% branch is
	/// <c>Main.rand.NextBool(3, 4)</c> (3 in 4), the documented "X out of Y" overload; the one-argument
	/// <c>NextBool(n)</c> is 1 in n, not n-1 in n.
	/// </summary>
	private const int PoisonTicks = 600;

	/// <summary>剩下25%概率造成7秒酸性毒液: 7 s = 420 ticks of the mapped <c>BuffID.Venom</c>.</summary>
	private const int VenomTicks = 420;

	public Vector2 FirstVelocity;

	public int ExpandTimer = 0;

	public float ScaleFactor = 1f;

	public List<Vector2> BubbleBound = new List<Vector2>();

	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.EnemyProjectiles;

	public override void SetDefaults()
	{
		Projectile.width = 30;
		Projectile.height = 30;

		Projectile.aiStyle = -1;
		Projectile.friendly = false;
		Projectile.hostile = true;
		Projectile.penetrate = 1;

		Projectile.tileCollide = true;
		Projectile.ignoreWater = false;
		Projectile.timeLeft = 300;
		Projectile.scale = 0;
	}

	public override void AI()
	{
		// A light bubble: a gentle drop with a capped fall speed.
		if (ExpandTimer == 0)
		{
			FirstVelocity = Projectile.velocity;
			ScaleFactor = Main.rand.NextFloat(0.85f, 1.15f);
			Projectile.velocity *= 0;
		}
		if (ExpandTimer < 60)
		{
			ExpandTimer++;
			Projectile.scale += MathF.Cos(ExpandTimer / 60f * MathHelper.PiOver2) * ScaleFactor;
			var oldCenter = Projectile.Center;
			Projectile.width = Projectile.height = (int)(Projectile.scale * 1.6f);
			Projectile.Center = oldCenter + new Vector2(Projectile.ai[0] * 5, -4) * 0.08f;
			;
			if (ExpandTimer == 60)
			{
				Projectile.velocity = FirstVelocity;
			}
			return;
		}
		Projectile.velocity.Y += Gravity * Projectile.scale * 0.02f;
		if (Projectile.velocity.Y > MaxFallSpeed)
		{
			Projectile.velocity.Y = MaxFallSpeed;
		}

		Projectile.rotation = 0;

		foreach (var proj in Main.projectile)
		{
			if (proj is not null && proj.active && proj.type != Projectile.type && proj.friendly && proj.damage > 0)
			{
				if (proj.Colliding(proj.Hitbox, Projectile.Hitbox))
				{
					Projectile.Kill();
					if (proj.penetrate > 0)
					{
						proj.penetrate--;
					}
				}
			}
		}
	}

	/// <summary>
	/// 不论何种方式都会有75%概率造成10秒中毒，剩下25%概率造成7秒酸性毒液: the bubble carries the same split as
	/// the creature's own contact damage. 酸性毒液 maps to the vanilla <c>BuffID.Venom</c>
	/// (04-DEVIATIONS.md section 10). tML documents this hook as running on the local client, so it is
	/// deliberately not wrapped in a multiplayer-client guard.
	/// </summary>
	/// <param name="target">The player the bubble burst on.</param>
	/// <param name="info">The resolved hit.</param>
	public override void OnHitPlayer(Player target, Player.HurtInfo info)
	{
		if (Main.rand.NextBool(3, 4))
		{
			// 75% -> 10 s (600 ticks) of 中毒.
			target.AddBuff(BuffID.Poisoned, PoisonTicks);
		}
		else
		{
			// the remaining 25% -> 7 s (420 ticks) of 酸性毒液.
			target.AddBuff(BuffID.Venom, VenomTicks);
		}
	}

	/// <summary>
	/// The bubble bursting. Client-only work, so it sits behind the dedicated-server guard (D-35/D-55)
	/// and reuses an existing Kelp Curtain dust rather than creating a new dust class (D-51).
	/// </summary>
	/// <param name="timeLeft">The projectile's remaining lifetime.</param>
	public override void OnKill(int timeLeft)
	{
		if (Main.dedServ)
		{
			return;
		}

		for (int k = 0; k < Projectile.scale; k++)
		{
			Vector2 startVel = new Vector2(0, MathF.Sqrt(Main.rand.NextFloat(1))).RotatedBy(Main.rand.NextFloat(MathHelper.TwoPi)) * Projectile.scale;
			var dust = new ToxicToadBubble_BreakDust
			{
				Velocity = startVel * 0.5f,
				Active = true,
				Visible = true,
				Position = Projectile.Center + startVel,
				MaxTime = Main.rand.Next(30, 40),
				Scale = Main.rand.Next(10, 16),
				ai = new float[] { Main.rand.NextFloat(1f, 8f), Projectile.timeLeft },
			};
			Ins.VFXManager.Add(dust);
		}
		for (int k = 0; k < 12; k++)
		{
			Vector2 startVel = new Vector2(0, MathF.Sqrt(Main.rand.NextFloat(1))).RotatedBy(Main.rand.NextFloat(MathHelper.TwoPi)) * Projectile.scale * 0.4f;
			var gas = new ToxicToad_PoisonGas
			{
				Velocity = startVel * 0.1f,
				Active = true,
				Visible = true,
				Position = Projectile.Center + startVel,
				MaxTime = Main.rand.Next(90, 120),
				Scale = Main.rand.Next(10, 16) * Projectile.scale / 60f,
				Rotation = Main.rand.NextFloat(MathHelper.TwoPi),
				ai = new float[] { Main.rand.NextFloat(), Projectile.timeLeft },
			};
			Ins.VFXManager.Add(gas);
		}
	}

	public void GenerateBubbleBound()
	{
		BubbleBound = new List<Vector2>();
		float radius = Projectile.scale;
		for (int k = 0; k < 121; k++)
		{
			Vector2 bound = new Vector2(0, radius + GetRandomValueMove(k) * 3).RotatedBy(k / 120f * MathHelper.TwoPi);
			BubbleBound.Add(bound);
		}
	}

	public float GetRandomValueMove(float index)
	{
		float value = 0;
		for (int i = 0; i < 2; i++)
		{
			float timeValue = (float)Main.timeForVisualEffects / 24f * MathF.Pow(2, i) + Projectile.whoAmI;
			timeValue = MathF.Cos(timeValue);
			value += MathF.Sin(index / 60f * MathHelper.TwoPi * MathF.Pow(2, i) * 0.5f + timeValue * MathF.Sin(index / 40f * MathHelper.TwoPi) * MathF.Pow(2, i)) * MathF.Pow(2, -i) * 0.2f;
		}
		return value;
	}

	public override bool PreDraw(ref Color lightColor)
	{
		Texture2D toxicGas_black = Commons.ModAsset.Point_Black.Value;
		Texture2D toxicGas = Commons.ModAsset.Point.Value;
		Color gasColor = new Color(0.4f, 0.6f, 0f, 0);
		gasColor = Lighting.GetColor(Projectile.Center.ToTileCoordinates(), gasColor);
		gasColor.A = 0;
		Main.EntitySpriteDraw(toxicGas_black, Projectile.Center - Main.screenPosition, null, Color.White, 0, toxicGas_black.Size() * 0.5f, Projectile.scale / 40f, SpriteEffects.None, 0);
		Main.EntitySpriteDraw(toxicGas, Projectile.Center - Main.screenPosition, null, gasColor, 0, toxicGas.Size() * 0.5f, Projectile.scale / 40f, SpriteEffects.None, 0);

		GenerateBubbleBound();
		if (BubbleBound.Count <= 0)
		{
			return false;
		}
		List<Vertex2D> bars_dark = new List<Vertex2D>();
		List<Vertex2D> bars = new List<Vertex2D>();
		List<Vertex2D> innerBound = new List<Vertex2D>();
		List<Vertex2D> highlightBound = new List<Vertex2D>();
		float width = 10f;

		float timeValue = (float)Main.timeForVisualEffects / 150f + Projectile.whoAmI / 7f;

		for (int k = 0; k < BubbleBound.Count; k++)
		{
			Vector2 bound = BubbleBound[k];
			Vector2 drawWorldPos = bound + Projectile.Center;
			Vector2 drawPos = drawWorldPos - Main.screenPosition;
			Vector2 radDir = Vector2.Normalize(bound) * width;
			Color drawColor = new Color(0.4f, 0.6f, 0f, 0);
			drawColor = Lighting.GetColor(drawWorldPos.ToTileCoordinates(), drawColor);
			drawColor.A = 0;

			bars_dark.Add(drawPos, Color.White, new Vector3(k / 30f, 0, 0));
			bars_dark.Add(drawPos - radDir, Color.White, new Vector3(k / 30f, 1, 0));

			bars.Add(drawPos, drawColor, new Vector3(k / 30f, 0, 0));
			bars.Add(drawPos - radDir, drawColor, new Vector3(k / 30f, 1, 0));

			Color toxicColor = Lighting.GetColor(drawWorldPos.ToTileCoordinates(), new Color(161, 77, 175));
			Color toxicColor2 = Lighting.GetColor(drawWorldPos.ToTileCoordinates(), new Color(161, 77, 175));
			toxicColor.A = 0;
			toxicColor2.A = 0;

			innerBound.Add(drawPos, toxicColor * 0.9f, new Vector3(k / 60f + timeValue, 0, 0));
			innerBound.Add(drawPos - radDir * 2, toxicColor2 * 0.1f, new Vector3(k / 60f + timeValue, 1, 0));

			Color highlightColor = Lighting.GetColor(drawWorldPos.ToTileCoordinates(), new Color(1f, 1f, 1f, 0)) * 2;
			highlightColor.A = 0;
			highlightBound.Add(drawPos, highlightColor, new Vector3(k / 40f - timeValue, 0.5f, 0));
			highlightBound.Add(drawPos - radDir * 2, highlightColor, new Vector3(k / 40f - timeValue, 0.7f, 0));
		}
		SpriteBatchState sBS = GraphicsUtils.GetState(Main.spriteBatch).Value;
		Main.spriteBatch.End();
		Main.spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointWrap, DepthStencilState.None, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
		if (bars.Count > 2)
		{
			Main.graphics.GraphicsDevice.Textures[0] = Commons.ModAsset.Wave_Full_Black.Value;
			Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, bars_dark.ToArray(), 0, bars_dark.Count - 2);

			Main.graphics.GraphicsDevice.Textures[0] = Commons.ModAsset.Wave_Full.Value;
			Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, bars.ToArray(), 0, bars.Count - 2);

			Main.graphics.GraphicsDevice.Textures[0] = Commons.ModAsset.Noise_Force_Field_Sparse.Value;
			Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, innerBound.ToArray(), 0, innerBound.Count - 2);

			Main.graphics.GraphicsDevice.Textures[0] = Commons.ModAsset.Textures_Star.Value;
			Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, highlightBound.ToArray(), 0, highlightBound.Count - 2);
		}
		Main.spriteBatch.End();
		Main.spriteBatch.Begin(sBS);

		Vector2 spotPos = Projectile.Center + new Vector2(-1, -1) * Projectile.scale * 0.35f;
		Texture2D highlightSpot = Commons.ModAsset.LightPoint2.Value;
		Color highlightColor2 = Lighting.GetColor(spotPos.ToTileCoordinates(), new Color(1f, 1f, 1f, 0)) * 2;
		highlightColor2.A = 0;
		Main.EntitySpriteDraw(highlightSpot, spotPos - Main.screenPosition, null, highlightColor2, 0, highlightSpot.Size() * 0.5f, 1f, SpriteEffects.None, 0);
		return false;
	}
}
