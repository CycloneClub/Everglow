using Everglow.Myth.TheFirefly.Items.Banners;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace Everglow.Myth.TheFirefly.NPCs;

public class FireflyPiranha : ModNPC
{
	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 2;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new()
		{
			Scale = 0.6f,
			Position = new Vector2(0, 6),
			PortraitScale = 1f,
			PortraitPositionYOverride = -14f,
			IsWet = true,
			Velocity = 2f,
		};
		Main.npcFrameCount[NPC.type] = 8;
	}

	public override void SetDefaults()
	{
		SpawnModBiomes = [ModContent.GetInstance<FireflyBiome>().Type];
		Banner = Type;
		BannerItem = ModContent.ItemType<FireflyPiranhaBanner>();
		NPC.damage = 24;
		NPC.width = 74;
		NPC.height = 64;
		NPC.defense = 33;
		NPC.lifeMax = 180;
		NPC.knockBackResist = 0.4f;
		NPC.value = 400;
		NPC.aiStyle = -1;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
	}

	public override void OnSpawn(IEntitySource source)
	{
		NPC.localAI[0] = 0;
		NPC.scale = Main.rand.NextFloat(0.85f, 1.15f);
	}

	private int physicalStrength = 1200;

	public override void AI()
	{
		if (NPC.wet)
		{
			if (!NPC.HasNPCTarget)
			{
				NPC.TargetClosest();
				WanderingWithoutTarget();
			}
			NPC.knockBackResist = 0.4f;
			NPC.noGravity = true;

			if (NPC.HasPlayerTarget && physicalStrength > 0)
			{
				Player player = Main.player[NPC.target];
				NormalAttack(player);
				physicalStrength -= 1;
				if (physicalStrength <= 2)
				{
					physicalStrength = -600;
					if (NPC.Center.X > player.Center.X)
					{
						NPC.velocity.X = -5;
					}
					else
					{
						NPC.velocity.X = 5;
					}
				}
			}
			if (NPC.HasPlayerTarget && physicalStrength <= 0)
			{
				Player player = Main.player[NPC.target];
				Wander(player);
				physicalStrength++;
				if (physicalStrength >= 0)
				{
					physicalStrength = 600;
				}
			}
			NPC.rotation = NPC.velocity.ToRotation() + (1 - NPC.spriteDirection) * MathF.PI / 2f;
		}
		else
		{
			NPC.knockBackResist = 0;
			if (physicalStrength > 0)
			{
				physicalStrength -= 1;
			}
			NPC.localAI[0] += 1;
			NPC.noGravity = false;
			NPC.velocity.Y += 0.15f;
			if (NPC.localAI[0] % 4 == 0 && NPC.collideY)
			{
				physicalStrength -= 100;
				NPC.velocity += new Vector2(Main.rand.NextFloat(-2f, 2f), Main.rand.NextFloat(-12f, -6f));
				NPC.rotation = Main.rand.NextFloat(-0.2f, 0.2f);
			}
			if (NPC.collideX)
			{
				physicalStrength -= 100;
				NPC.velocity += new Vector2(Main.rand.NextFloat(-6f, 6f), Main.rand.NextFloat(-4f, -2f));
				NPC.rotation = Main.rand.NextFloat(-0.2f, 0.2f);
			}
			NPC.velocity *= MathF.Pow(0.996f, NPC.velocity.Length());
			if (physicalStrength > 0)
			{
				NPC.rotation = NPC.velocity.ToRotation() + (1 - NPC.spriteDirection) * MathF.PI / 2f;
			}
			else
			{
				NPC.rotation += MathF.Sin((float)Main.timeForVisualEffects * 0.03f + NPC.whoAmI) * 0.03f;
			}
		}
		if (NPC.velocity.X > 0)
		{
			NPC.spriteDirection = 1;
		}
		if (NPC.velocity.X < 0)
		{
			NPC.spriteDirection = -1;
		}
	}

	private void NormalAttack(Player target)
	{
		Vector2 toPlayer = target.Center - NPC.Center;
		if (toPlayer.Length() > 200f && Collision.CanHit(NPC, target) && target.wet)
		{
			if (toPlayer.Length() > 600f)
			{
				NPC.target = 255;
				return;
			}
			Vector2 velocityRotation = toPlayer.SafeNormalize(Vector2.Zero) * 15f;
			float mulVelocity = 0.15f * NPC.scale;
			NPC.velocity = velocityRotation * mulVelocity + NPC.velocity * (1 - mulVelocity);
			NPC.velocity.Y *= 0.85f;
		}
		if (toPlayer.Length() > 160f && toPlayer.Length() <= 200f && Collision.CanHit(NPC, target))
		{
			if (Main.rand.NextBool(20))
			{
				Vector2 velocityRotation = toPlayer.SafeNormalize(Vector2.Zero) * 45f;
				NPC.velocity = velocityRotation * 0.55f + NPC.velocity * 0.45f;
			}
		}
	}

	private void WanderingWithoutTarget()
	{
		int waterDepth = 0;
		int x = (int)(NPC.Center.X / 16f);
		if (x < 20 || x > Main.maxTilesX - 20)
		{
			NPC.active = false;
			return;
		}
		while (Main.tile[x, (int)(NPC.Center.Y / 16f) - waterDepth].LiquidAmount > 0)
		{
			int y = (int)(NPC.Center.Y / 16f) - waterDepth;
			if (y < 20 || y > Main.maxTilesY - 20)
			{
				NPC.active = false;
				return;
			}
			waterDepth++;
		}
		if (Main.rand.NextBool(200))
		{
			NPC.velocity.X *= -1;
		}
		if (waterDepth <= 5)
		{
			if (NPC.velocity.Y < 1f)
			{
				NPC.velocity.Y += 0.03f;
			}
		}
		else
		{
			if (NPC.velocity.Y > -1f)
			{
				NPC.velocity.Y -= 0.03f;
			}
		}
		if (MathF.Abs(NPC.velocity.Y) > 2f)
		{
			NPC.velocity.Y *= 0.94f;
		}
		if (MathF.Abs(NPC.velocity.X) > 10f)
		{
			NPC.velocity.X *= 0.96f;
		}
		if (MathF.Abs(NPC.velocity.X) < 5f)
		{
			NPC.velocity.X *= 1.04f;
			if (MathF.Abs(NPC.velocity.X) == 0)
			{
				NPC.velocity.X += Main.rand.NextFloat(-0.1f, 0.1f);
			}
		}
		if (NPC.collideX)
		{
			NPC.velocity.X *= -1f;
		}
	}

	private void Wander(Player target)
	{
		int waterDepth = 0;
		int x = (int)(NPC.Center.X / 16f);
		if (x < 20 || x > Main.maxTilesX - 20)
		{
			NPC.active = false;
			return;
		}
		while (Main.tile[x, (int)(NPC.Center.Y / 16f) - waterDepth].LiquidAmount > 0)
		{
			int y = (int)(NPC.Center.Y / 16f) - waterDepth;
			if (y < 20 || y > Main.maxTilesY - 20)
			{
				NPC.active = false;
				return;
			}
			waterDepth++;
		}
		Vector2 toPlayer = target.Center - NPC.Center;
		if (MathF.Abs(toPlayer.X) > 200 && Main.rand.NextBool(200))
		{
			Vector2 velocityRotation = toPlayer.SafeNormalize(Vector2.Zero) * 5f;
			NPC.velocity.Y = velocityRotation.Y;
			if (NPC.Center.X > target.Center.X)
			{
				NPC.velocity.X = -5 * NPC.scale;
			}
			else
			{
				NPC.velocity.X = 5 * NPC.scale;
			}
			NPC.velocity.Y *= 0.4f;
		}
		if (waterDepth <= 5)
		{
			if (NPC.velocity.Y < 1f)
			{
				NPC.velocity.Y += 0.03f;
			}
		}
		else
		{
			if (NPC.velocity.Y > -1f)
			{
				NPC.velocity.Y -= 0.03f;
			}
		}
		if (MathF.Abs(NPC.velocity.Y) > 2f)
		{
			NPC.velocity.Y *= 0.94f;
		}
	}

	public override void FindFrame(int frameHeight)
	{
		const int swimFrames = 4;
		float frameSpeed = Math.Max(Math.Abs(NPC.velocity.X), 0.5f) / 15f;
		NPC.frameCounter += frameSpeed;
		NPC.frameCounter %= swimFrames;
		NPC.frame.Y = (int)NPC.frameCounter * frameHeight;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		Vector2 center = NPC.Center - screenPos;
		Vector2 origin = NPC.frame.Size() * 0.5f;
		SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		spriteBatch.Draw(TextureAssets.Npc[Type].Value, center, NPC.frame, drawColor, NPC.rotation, origin, NPC.scale, effects, 0f);
		spriteBatch.Draw(ModAsset.FireflyPiranha_Glow.Value, center, NPC.frame, new Color(160, 160, 160, 0), NPC.rotation, origin, NPC.scale, effects, 0f);
		return false;
	}

	public override void OnKill()
	{
		Gore.NewGore(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, Main.rand.Next(40)).RotatedByRandom(6.283),
			   new Vector2(0, Main.rand.NextFloat(8)).RotatedByRandom(6.283), ModContent.Find<ModGore>("Everglow/FireflyPiranha0").Type);
		Gore.NewGore(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, Main.rand.Next(40)).RotatedByRandom(6.283),
			   new Vector2(0, Main.rand.NextFloat(8)).RotatedByRandom(6.283), ModContent.Find<ModGore>("Everglow/FireflyPiranha1").Type);
		Gore.NewGore(NPC.GetSource_FromAI(), NPC.Center + new Vector2(0, Main.rand.Next(40)).RotatedByRandom(6.283),
			   new Vector2(0, Main.rand.NextFloat(8)).RotatedByRandom(6.283), ModContent.Find<ModGore>("Everglow/FireflyPiranha2").Type);
		for (int f = 0; f < 24; f++)
		{
			Vector2 v0 = new Vector2(0, Main.rand.NextFloat(15f)).RotatedByRandom(6.283);
			Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, ModContent.DustType<Dusts.NavyBlood>(), v0.X, v0.Y, 0, default, Main.rand.NextFloat(0.85f, 1.25f));
		}
	}

	public override void OnHitByProjectile(Projectile projectile, NPC.HitInfo hit, int damageDone)
	{
		NPC.target = projectile.owner;
		for (int f = 0; f < 4; f++)
		{
			Vector2 v0 = new Vector2(0, Main.rand.NextFloat(6f)).RotatedByRandom(6.283);
			Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, ModContent.DustType<Dusts.NavyBlood>(), v0.X, v0.Y, 0, default, Main.rand.NextFloat(0.85f, 1.75f));
		}
	}

	public override void OnHitByItem(Player player, Item item, NPC.HitInfo hit, int damageDone)
	{
		NPC.target = player.whoAmI;
		for (int f = 0; f < 4; f++)
		{
			Vector2 v0 = new Vector2(0, Main.rand.NextFloat(6f)).RotatedByRandom(6.283);
			Dust.NewDustDirect(NPC.position, NPC.width, NPC.height, ModContent.DustType<Dusts.NavyBlood>(), v0.X, v0.Y, 0, default, Main.rand.NextFloat(0.85f, 1.75f));
		}
	}
}
