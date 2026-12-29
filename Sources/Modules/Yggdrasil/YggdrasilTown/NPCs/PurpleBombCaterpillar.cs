using Everglow.Commons.Utilities;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Banners;
using Terraria.GameContent.Bestiary;
using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.YggdrasilTown.Projectiles.Enemies;
using Everglow.Yggdrasil.YggdrasilTown.VFXs.NPCEffects;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown.NPCs;

public class PurpleBombCaterpillar : ModNPC
{
	public float MoveTimer = 0;

	public float MoveScale = 1f;

	public float GlowValue = 1f;

	public bool Angry = false;

	public bool Sleep = false;

	public int TiltBlockTimer = 0;

	public List<Vector2> BottomPoints_Current = new List<Vector2>();

	public List<Vector2> BottomPoints_Trend = new List<Vector2>();

	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 1;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Scale = 0.5f };
		Main.npcFrameCount[NPC.type] = 10;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.DayTime);
	}

	public override void SetDefaults()
	{
		SpawnModBiomes = [ModContent.GetInstance<LampWoodForest>().Type];
		Banner = Type;
		BannerItem = ModContent.ItemType<PurpleBombCaterpillarBanner>();
		NPC.width = 88;
		NPC.height = 36;
		NPC.lifeMax = 70;
		NPC.damage = 18;
		NPC.defense = 6;
		NPC.friendly = false;
		NPC.aiStyle = -1;
		NPC.knockBackResist = 0.5f;
		NPC.value = 100;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		MoveTimer = 0;
	}

	public override void OnSpawn(IEntitySource source)
	{
		NPC.scale = Main.rand.NextFloat(0.85f, 1.15f);
		NPC.direction = Main.rand.NextBool() ? 1 : -1;
	}

	public override void FindFrame(int frameHeight)
	{
		if (NPC.IsABestiaryIconDummy)
		{
			NPC.frameCounter++;
			int step = (int)(NPC.frameCounter / 8 % 18);
			NPC.frame.Y = Math.Min(step, 18 - step) * frameHeight;
			return;
		}

		if (Sleep)
		{
			if (NPC.frame.Y < frameHeight * 9)
			{
				NPC.frameCounter++;
				if (NPC.frameCounter >= 10)
				{
					NPC.frameCounter = 0;

					NPC.frame.Y += frameHeight;
				}
			}
		}
		else
		{
			if (NPC.frame.Y > 0)
			{
				NPC.frameCounter++;
				if (NPC.frameCounter >= 10)
				{
					NPC.frameCounter = 0;

					NPC.frame.Y -= frameHeight;
				}
			}
		}
	}

	public override void AI()
	{
		UpdateRotation();
		if (!Angry)
		{
			IdleAI();
			return;
		}
		int oldDir = NPC.direction;
		NPC.TargetClosest();
		if (NPC.target < 0)
		{
			IdleAI();
			return;
		}
		Player player = Main.player[NPC.target];
		if (!Collision.CanHit(NPC, player))
		{
			NPC.direction = oldDir;
			NPC.target = -1;
			IdleAI();
			return;
		}
		if (MoveTimer > 60)
		{
			MoveTimer = 0;
			if (!Angry && Main.rand.NextBool(12))
			{
				Sleep = true;
			}
		}
		GlowValue = 1f;
		MoveTimer++;
		MoveScale = 1f;
		NPC.FaceTarget();
		UpdateMoveAndLight();
	}

	public void IdleAI()
	{
		if (Sleep)
		{
			NPC.velocity.X *= 0.5f;
			GlowValue = 0.3f;
			MoveScale = 0f;
			MoveTimer += 0.01f;
			if (MoveTimer > 6)
			{
				if (Main.rand.NextBool(600))
				{
					Sleep = false;
				}
			}
			if (MoveTimer > 12)
			{
				Sleep = false;
			}
		}
		else
		{
			GlowValue = 0.5f;
			MoveScale = 0.3f;
			if (MoveTimer < 15f)
			{
				MoveTimer += 0.25f;
			}
			else
			{
				MoveTimer++;
			}
		}
		UpdateMoveAndLight();
	}

	public void UpdateMoveAndLight()
	{
		if (!NPC.collideX && !NPC.collideY)
		{
			if (NPC.velocity.Length() <= 0)
			{
				TiltBlockTimer++;
			}
			else
			{
				TiltBlockTimer = 0;
			}
		}
		else
		{
			TiltBlockTimer = 0;
		}
		if (TiltBlockTimer > 5)
		{
			NPC.velocity.Y -= 10 * NPC.scale;
			NPC.position.Y -= 16;
			NPC.velocity.X = NPC.direction * 2f;
		}
		if (Sleep)
		{
			Lighting.AddLight(NPC.Center, new Vector3(1f, 0.05f, 0.6f) * GlowValue);
			return;
		}
		if (MoveTimer > 60)
		{
			MoveTimer = Main.rand.Next(15);
			// if (!Angry && Main.rand.NextBool(12))
			// {
			// Sleep = true;
			// MoveTimer = 0;
			// }
		}
		if (MoveTimer % 60 == 15)
		{
			if (NPC.target < 0)
			{
				if (Main.rand.NextBool(15))
				{
					NPC.direction *= -1;
				}
			}
			if (NPC.collideY)
			{
				NPC.spriteDirection = NPC.direction;
			}
			else
			{
				MoveTimer = 0;
			}
		}
		if (MoveTimer % 60 == 30)
		{
			NPC.velocity.X += NPC.spriteDirection * 6 * MoveScale * NPC.scale;
		}
		else
		{
			if (NPC.collideY)
			{
				NPC.velocity *= 0.95f;
			}
			else
			{
				NPC.velocity *= 0.999f;
				NPC.velocity.Y += 0.25f;
			}
			if (MoveTimer % 60 == 31 && NPC.collideX)
			{
				if (NPC.target >= 0)
				{
					Player player = Main.player[NPC.target];
					if (Collision.CanHit(NPC, player))
					{
						NPC.velocity.Y -= MathF.Abs(NPC.oldVelocity.X) * 0.5f;
						NPC.velocity.X = NPC.oldVelocity.X * 0.5f;
					}
					else
					{
						NPC.velocity.X = -NPC.oldVelocity.X * 0.5f;
						NPC.direction *= -1;
						NPC.spriteDirection = NPC.direction;
					}
				}
				else
				{
					NPC.velocity.X = -NPC.oldVelocity.X * 0.5f;
					NPC.direction *= -1;
					NPC.spriteDirection = NPC.direction;
				}
			}
		}
		if (NPC.collideY && NPC.velocity.Y >= 0 && NPC.velocity.X != 0)
		{
			// 原版跨步只检查前端，长身体还要确认背部上方有空间。
			Vector2 position = NPC.position;
			float stepSpeed = NPC.stepSpeed;
			float gfxOffY = NPC.gfxOffY;
			Collision.StepUp(ref position, ref NPC.velocity, NPC.width, NPC.height, ref stepSpeed, ref gfxOffY);
			if (position.Y < NPC.position.Y && !Collision.SolidCollision(position, NPC.width, NPC.height))
			{
				NPC.position = position;
				NPC.stepSpeed = stepSpeed;
				NPC.gfxOffY = gfxOffY;
			}
		}
		Lighting.AddLight(NPC.Center, new Vector3(1f, 0.05f, 0.6f) * GlowValue);
	}

	public void UpdateRotation()
	{
		float squzzeValue = 1f;
		float originX = 0.5f;
		if (MoveTimer % 60 is >= 15 and < 30)
		{
			squzzeValue = (MoveTimer % 60 - 15f) / 15f * 0.3f * MoveScale;
			originX -= squzzeValue * 0.5f * NPC.spriteDirection;
			squzzeValue = 1 - squzzeValue;
		}
		if (MoveTimer % 60 is >= 30 and <= 45)
		{
			float value = MoveTimer % 60 - 30f;
			squzzeValue = MathF.Sin(value * 0.5f - MathHelper.PiOver2) / (value + 3f) * 1f * MoveScale;
			originX -= squzzeValue * 0.5f * NPC.spriteDirection;
			squzzeValue = 1 - squzzeValue;
		}
		BottomPoints_Trend = new List<Vector2>();
		for (int i = 0; i <= 10; i++)
		{
			Vector2 foot = NPC.Bottom + new Vector2(squzzeValue * 98 * NPC.scale * (i / 10f - originX), 0).RotatedBy(NPC.rotation);
			if (!Collision.IsWorldPointSolid(foot))
			{
				for (int j = 0; j < 8; j++)
				{
					if (!Collision.IsWorldPointSolid(foot))
					{
						foot += new Vector2(0, 2).RotatedBy(NPC.rotation);
					}
					else
					{
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < 8; j++)
				{
					if (Collision.IsWorldPointSolid(foot))
					{
						foot -= new Vector2(0, 2).RotatedBy(NPC.rotation);
					}
					else
					{
						foot += new Vector2(0, 2).RotatedBy(NPC.rotation);
						break;
					}
				}
			}
			BottomPoints_Trend.Add(foot);
			if (BottomPoints_Current.Count <= i)
			{
				BottomPoints_Current.Add(foot);
			}
		}
		NPC.rotation = (BottomPoints_Trend[^1] - BottomPoints_Trend[0]).ToRotationSafe();
		for (int i = 0; i < BottomPoints_Trend.Count; i++)
		{
			BottomPoints_Current[i] = new Vector2(BottomPoints_Trend[i].X, BottomPoints_Current[i].Y * 0.75f + BottomPoints_Trend[i].Y * 0.25f);
		}
	}

	public override void HitEffect(NPC.HitInfo hit)
	{
		Sleep = false;
		for (int g = 0; g < 11; g++)
		{
			Vector2 vel = new Vector2(0, Main.rand.NextFloat(24, 72)).RotatedByRandom(MathHelper.TwoPi);
			float dropScale = Main.rand.NextFloat(6f, 12f);
			var blood = new PurpleBombCaterpillarBloodDrop
			{
				Velocity = vel / dropScale,
				Active = true,
				Visible = true,
				Position = NPC.position + new Vector2(Main.rand.NextFloat(0, NPC.width), Main.rand.NextFloat(0, NPC.height)) + new Vector2(Main.rand.NextFloat(-6f, 6f), 0).RotatedByRandom(6.283),
				MaxTime = Main.rand.Next(42, 84),
				Scale = dropScale,
				Rotation = Main.rand.NextFloat(6.283f),
				ai = new float[] { 0f, Main.rand.NextFloat(0.0f, 4.93f) },
			};
			Ins.VFXManager.Add(blood);
		}
		Angry = true;
	}

	public override void OnKill()
	{
		KillEffect();
	}

	public void KillEffect()
	{
		Projectile p0 = Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, Vector2.zeroVector, ModContent.ProjectileType<PurpleBombCaterpillarDeath>(), 10, 3.5f, owner: -1);
		p0.Bottom = NPC.Bottom;
		p0.scale = NPC.scale;
		p0.direction = NPC.direction;
		p0.spriteDirection = NPC.spriteDirection;
		PurpleBombCaterpillarDeath pBCD = p0.ModProjectile as PurpleBombCaterpillarDeath;
		if (pBCD is not null)
		{
			pBCD.Deadbody_BottomPoints_Current = BottomPoints_Current;
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		Texture2D eyeStalks = ModAsset.PurpleBombCaterpillar.Value;
		Texture2D eyeStalks_glow = ModAsset.PurpleBombCaterpillar_Glow.Value;
		Texture2D body = ModAsset.PurpleBombCaterpillar_Body.Value;
		Texture2D body_glow = ModAsset.PurpleBombCaterpillar_Body_Glow.Value;
		SpriteEffects flip = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;

		Vector2 drawBottom = NPC.Bottom + new Vector2(0, NPC.gfxOffY);
		Vector2 bottom = drawBottom - screenPos;
		Color glow = new Color(1f, 0.65f, 0.25f, 0) * (NPC.IsABestiaryIconDummy ? 0.65f : GlowValue);
		if (BottomPoints_Current.Count < 2)
		{
			Vector2 bodyOrigin = body.Size() * new Vector2(0.5f, 0.95f);
			spriteBatch.Draw(body, bottom, null, drawColor, NPC.rotation, bodyOrigin, NPC.scale, flip, 0f);
			spriteBatch.Draw(body_glow, bottom, null, glow, NPC.rotation, bodyOrigin, NPC.scale, flip, 0f);
		}
		else
		{
			float squzzeValue = 1f;
			if (MoveTimer % 60 is >= 15 and < 30)
			{
				squzzeValue = 1f - (MoveTimer % 60 - 15f) / 15f * 0.3f * MoveScale;
			}
			if (MoveTimer % 60 is >= 30 and <= 45)
			{
				float value = MoveTimer % 60 - 30f;
				squzzeValue = 1f - MathF.Sin(value * 0.5f - MathHelper.PiOver2) / (value + 3f) * MoveScale;
			}

			List<Vertex2D> body_bars = new List<Vertex2D>();
			List<Vertex2D> body_glow_bars = new List<Vertex2D>();
			for (int i = 0; i < BottomPoints_Current.Count; i++)
			{
				Vector2 foot = BottomPoints_Current[i];
				Vector2 top = drawBottom + new Vector2(squzzeValue * 98 * NPC.scale * (i / 10f - 0.5f), -36 * (2 - squzzeValue) * NPC.scale).RotatedBy(NPC.rotation);
				float value = i / (float)(BottomPoints_Current.Count - 1);
				if (NPC.spriteDirection == -1)
				{
					value = 1 - value;
				}
				body_bars.Add(foot - screenPos, drawColor, new Vector3(value, 1f, 0f));
				body_bars.Add(top - screenPos, drawColor, new Vector3(value, 0f, 0f));

				body_glow_bars.Add(foot - screenPos, glow, new Vector3(value, 1f, 0f));
				body_glow_bars.Add(top - screenPos, glow, new Vector3(value, 0f, 0f));
			}
			if (body_bars.Count > 0)
			{
				Main.graphics.GraphicsDevice.Textures[0] = body;
				Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, body_bars.ToArray(), 0, body_bars.Count - 2);
			}
			if (body_glow_bars.Count > 0)
			{
				Main.graphics.GraphicsDevice.Textures[0] = body_glow;
				Main.graphics.GraphicsDevice.DrawUserPrimitives(PrimitiveType.TriangleStrip, body_glow_bars.ToArray(), 0, body_glow_bars.Count - 2);
			}
		}

		Vector2 eyeOrigin = NPC.frame.Size() * new Vector2(0.5f, 0.95f);
		Rectangle glowFrame = NPC.frame;
		glowFrame.Width = eyeStalks_glow.Width;
		Vector2 glowOrigin = eyeOrigin;
		if (flip == SpriteEffects.FlipHorizontally)
		{
			glowOrigin.X -= NPC.frame.Width - glowFrame.Width;
		}
		spriteBatch.Draw(eyeStalks, bottom, NPC.frame, drawColor, NPC.rotation, eyeOrigin, NPC.scale, flip, 0f);
		spriteBatch.Draw(eyeStalks_glow, bottom, glowFrame, glow, NPC.rotation, glowOrigin, NPC.scale, flip, 0f);
		return false;
	}
}
