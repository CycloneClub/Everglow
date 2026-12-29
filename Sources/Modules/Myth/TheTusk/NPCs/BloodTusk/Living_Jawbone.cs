using Everglow.Commons.Mechanics.Miscs;
using Everglow.Commons.VFX.CommonVFXDusts;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace Everglow.Myth.TheTusk.NPCs.BloodTusk;

[NoGameModeScale]
public class Living_Jawbone : ModNPC
{
	public bool OpenMouth = false;

	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 2;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new()
		{
			Scale = 0.8f,
			Position = new Vector2(-20, -11),
			PortraitScale = 1.25f,
			PortraitPositionXOverride = -31f,
			PortraitPositionYOverride = -31f,
			SpriteDirection = 1,
		};
	}

	public override void SetDefaults()
	{
		SpawnModBiomes = [ModContent.GetInstance<TuskBiome>().Type];
		NPC.width = 30;
		NPC.height = 30;
		NPC.friendly = false;
		NPC.noTileCollide = false;
		NPC.damage = Main.masterMode ? 48 : Main.expertMode ? 36 : 24;
		NPC.lifeMax = Main.masterMode ? 240 : Main.expertMode ? 160 : 80;
		NPC.behindTiles = true;
		NPC.HitSound = SoundID.DD2_SkeletonHurt;
		NPC.DeathSound = SoundID.DD2_SkeletonDeath;
	}

	public override void OnSpawn(IEntitySource source)
	{
		for (int g = 0; g < 4; g++)
		{
			var blood = new BloodDrop
			{
				Velocity = NPC.velocity.RotatedBy(Main.rand.NextFloat(-0.1f, 0.1f)) * Main.rand.NextFloat(0.4f, 1.1f),
				Active = true,
				Visible = true,
				Position = NPC.Center,
				MaxTime = Main.rand.Next(54, 74),
				Scale = Main.rand.NextFloat(6f, 25f),
				Rotation = Main.rand.NextFloat(6.283f),
				ai = new float[] { 0f, Main.rand.NextFloat(0.0f, 4.93f) },
			};
			Ins.VFXManager.Add(blood);
		}
		for (int g = 0; g < 2; g++)
		{
			var blood = new BloodSplash
			{
				Velocity = NPC.velocity.RotatedBy(Main.rand.NextFloat(-0.1f, 0.1f)) * Main.rand.NextFloat(0.4f, 1.1f),
				Active = true,
				Visible = true,
				Position = NPC.Center,
				MaxTime = Main.rand.Next(54, 74),
				Scale = Main.rand.NextFloat(6f, 18f),
				ai = new float[] { Main.rand.NextFloat(0.0f, 0.93f), 0, Main.rand.NextFloat(20.0f, 40.0f) },
			};
			Ins.VFXManager.Add(blood);
		}
	}

	public override void AI()
	{
		NPC.rotation = NPC.velocity.ToRotation();
		NPC.velocity.Y += 0.2f;
		NPC.velocity *= 0.99f;
		NPC.TargetClosest(false);
		Player player = Main.player[NPC.target];
		NPC.velocity.X += 0.1f * Math.Sign(player.Center.X - NPC.Center.X);
		if (!OpenMouth)
		{
			NPC.ai[0] = 0;
			if (Main.rand.NextBool(24))
			{
				OpenMouth = true;
			}
		}
		else
		{
			NPC.ai[0] = (float)Utils.Lerp(NPC.ai[0], 2, 0.06f);
			if (NPC.ai[0] > 1.8f)
			{
				SoundEngine.PlaySound(SoundID.DD2_SkeletonDeath.WithVolume(0.4f * NPC.scale), NPC.Center);
				NPC.ai[0] = 0;
				OpenMouth = false;
			}
		}
		if (Collision.SolidCollision(NPC.Center + new Vector2(NPC.velocity.X, 0), 0, 0))
		{
			NPC.velocity.X *= -0.6f;
		}
		if (NPC.collideY)
		{
			if (Main.rand.NextBool(15))
			{
				NPC.velocity.Y -= Main.rand.NextFloat(4f, 8f);
			}
		}
	}

	public override void FindFrame(int frameHeight)
	{
		if (NPC.IsABestiaryIconDummy)
		{
			NPC.frameCounter = (NPC.frameCounter + 1) % 60;
			float time = (float)NPC.frameCounter;
			float opening = MathF.Min(time / 36f, (42f - time) / 6f);
			NPC.ai[0] = MathHelper.SmoothStep(0f, 0.45f, MathHelper.Clamp(opening, 0f, 1f));
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		if (NPC.IsABestiaryIconDummy)
		{
			drawColor = NPC.GetAlpha(drawColor);
		}

		float angle = NPC.ai[0];
		Vector2 center = NPC.Center - screenPos;
		Vector2 hinge = new Vector2(8f, 18f);
		SpriteEffects effects = NPC.spriteDirection == -1 ? SpriteEffects.FlipVertically : SpriteEffects.None;
		spriteBatch.Draw(ModAsset.Living_Jawbone_Up.Value, center, null, drawColor, NPC.rotation + angle, hinge, NPC.scale, effects, 0f);
		spriteBatch.Draw(ModAsset.Living_Jawbone_Down.Value, center, null, drawColor, NPC.rotation - angle, hinge, NPC.scale, effects, 0f);
		return false;
	}

	public override void OnKill()
	{
		Gore.NewGore(NPC.GetSource_FromAI(), NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)), new Vector2(0, -Main.rand.NextFloat(2, 4)).RotatedByRandom(MathHelper.TwoPi) + NPC.velocity, ModContent.Find<ModGore>("Everglow/Living_Jawbone_Gore0").Type);
		Gore.NewGore(NPC.GetSource_FromAI(), NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height)), new Vector2(0, -Main.rand.NextFloat(2, 4)).RotatedByRandom(MathHelper.TwoPi) + NPC.velocity, ModContent.Find<ModGore>("Everglow/Living_Jawbone_Gore1").Type);
		for (int i = 0; i < 16; i++)
		{
			Vector2 pos = NPC.position + new Vector2(Main.rand.NextFloat(NPC.width), Main.rand.NextFloat(NPC.height));
			Dust dust = Dust.NewDustDirect(pos, 0, 0, ModContent.DustType<Dusts.TuskBreak_Small>());
			dust.velocity = NPC.velocity + new Vector2(0, -Main.rand.NextFloat(0.7f, 1.2f)).RotatedByRandom(MathHelper.TwoPi);
		}
	}
}
