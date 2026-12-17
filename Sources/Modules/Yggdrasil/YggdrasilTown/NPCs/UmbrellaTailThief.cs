using Everglow.Commons.Utilities;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Banners;
using Terraria.GameContent.Bestiary;
using Everglow.Yggdrasil.Common;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown.NPCs;

public class UmbrellaTailThief : ModNPC
{
	public bool Flying = false;

	public int FlyTimer = 0;

	public int SwitchStateCooling = 0;

	public int JumpTimer = 0;

	public override void SetStaticDefaults()
	{
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Velocity = 1f, Scale = 0.56f };
		Main.npcFrameCount[NPC.type] = 6;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.Add(ModContent.GetInstance<LampWoodForest>().ModBiomeBestiaryInfoElement);
		bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.DayTime);
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(LocalizationUtils.GetHabitatLocalizationKey("LampWoodDay")));
	}

	public override void SetDefaults()
	{
		Banner = Type;
		BannerItem = ModContent.ItemType<UmbrellaTailThiefBanner>();
		NPC.width = 30;
		NPC.height = 30;
		NPC.lifeMax = 75;
		NPC.damage = 18;
		NPC.defense = 8;
		NPC.friendly = false;
		NPC.aiStyle = -1;
		NPC.knockBackResist = 0.5f;
		NPC.value = 100;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		AIType = NPCID.WalkingAntlion;
	}

	public override void OnSpawn(IEntitySource source)
	{
		JumpTimer = Main.rand.Next(120, 1200);
		NPC.scale = Main.rand.NextFloat(0.85f, 1.15f);
	}

	public override void FindFrame(int frameHeight)
	{
		// Vanilla AI
		if (FlyTimer <= 0)
		{
			if (FlyTimer > 0)
			{
				FlyTimer--;
			}
			NPC.frame.Width = 114;
			NPC.frame.Height = 70;
			Vector2 oldBottom = NPC.Bottom;
			NPC.width = 30;
			NPC.height = 30;
			NPC.Bottom = oldBottom;
			NPC.rotation = 0f;
			if (NPC.velocity.Y == 0f)
			{
				NPC.spriteDirection = NPC.direction;
			}
			else if (NPC.velocity.Y < 0f)
			{
				NPC.frameCounter = 0;
			}

			NPC.frameCounter += Math.Abs(NPC.velocity.X) * 1.1f;
			if (NPC.frameCounter < 6)
			{
				NPC.frame.Y = 0;
			}
			else if (NPC.frameCounter < 12)
			{
				NPC.frame.Y = frameHeight;
			}
			else if (NPC.frameCounter < 18)
			{
				NPC.frame.Y = frameHeight * 2;
			}
			else if (NPC.frameCounter < 24)
			{
				NPC.frame.Y = frameHeight * 3;
			}
			else if (NPC.frameCounter < 30)
			{
				NPC.frame.Y = frameHeight * 4;
			}
			else
			{
				NPC.frameCounter = 0;
			}
		}
		else
		{
			NPC.frame.Width = 146;
			NPC.frame.Height = 134;
			NPC.width = 30;
			NPC.height = 30;
			NPC.frame.Y = 134 * (FlyTimer / 5);
		}
	}

	public override void AI()
	{
		UpdateFlying();
		int distanceOverTiles = CheckSpaceDown(NPC.Bottom);
		if (SwitchStateCooling <= 0)
		{
			if (Flying != distanceOverTiles >= 128)
			{
				SwitchStateCooling = 60;
			}
			Flying = distanceOverTiles >= 128;
		}
		if (SwitchStateCooling > 0)
		{
			SwitchStateCooling--;
		}

		if (FlyTimer <= 0)
		{
			if (JumpTimer <= 0 && NPC.collideY)
			{
				JumpTimer = Main.rand.Next(120, 1200);
				NPC.velocity.Y = -Main.rand.NextFloat(12f, 17f);
				if (NPC.target >= 0)
				{
					Player target = Main.player[NPC.target];
					NPC.FaceTarget();
					NPC.spriteDirection = NPC.direction;
					NPC.velocity.X = (target.Center.X - NPC.Center.X) * 0.02f;
					if (MathF.Abs(NPC.velocity.X) > 8f)
					{
						NPC.velocity.X = MathF.Sign(NPC.velocity.X) * 8f;
					}
				}
			}
			else
			{
				NPC.noGravity = false;
				NPC.type = NPCID.WalkingAntlion;
				NPC.AI_003_Fighters();
				NPC.type = ModContent.NPCType<UmbrellaTailThief>();
				JumpTimer--;
			}
		}
		else
		{
			NPC.noGravity = true;
			NPC.velocity.X = MathF.Sin((float)Main.time * 0.03f + NPC.whoAmI) * 0.1f + NPC.velocity.X * 0.9f;
			if (NPC.velocity.X > 0)
			{
				NPC.spriteDirection = 1;
			}
			if (NPC.velocity.X < 0)
			{
				NPC.spriteDirection = -1;
			}
			if (NPC.velocity.Y < 1f)
			{
				NPC.velocity.Y += 0.1f;
			}
			else
			{
				NPC.velocity.Y -= 0.1f;
			}
			Lighting.AddLight(NPC.Top, new Vector3(1f, 0.75f, 0.1f) * 0.5f);
		}
	}

	public int CheckSpaceDown_CanBeNeg(Vector2 pos)
	{
		if (!Collision.IsWorldPointSolid(pos))
		{
			for (int j = 0; j < 32; j++)
			{
				if (!Collision.IsWorldPointSolid(pos))
				{
					pos += new Vector2(0, 2);
				}
				else
				{
					return j * 2;
				}
			}
			return 64;
		}
		else
		{
			for (int j = 0; j < 32; j++)
			{
				if (Collision.IsWorldPointSolid(pos))
				{
					pos -= new Vector2(0, 2);
				}
				else
				{
					return -j * 2 + 2;
				}
			}
			return -64;
		}
	}

	public int CheckSpaceDown(Vector2 worldPos)
	{
		for (int h = 0; h < 1600; h += 8)
		{
			if (Collision.IsWorldPointSolid(worldPos + new Vector2(0, h)))
			{
				return h;
			}
		}
		return 0;
	}

	public void UpdateFlying()
	{
		if (!Flying)
		{
			if (FlyTimer > 0)
			{
				FlyTimer--;
			}
		}
		else
		{
			if (FlyTimer < 20)
			{
				FlyTimer++;
			}
		}
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
	{
		target.AddBuff(BuffID.Poisoned, 600);
	}

	public override void OnKill()
	{
		if (!Main.dedServ)
		{
			for (int i = 0; i < 13; i++)
			{
				if (i == 5 && Flying)
				{
					continue;
				}
				if (i is >= 1 and <= 3 && !Flying)
				{
					continue;
				}
				Vector2 v0 = new Vector2(0, Main.rand.NextFloat(0, 6f)).RotatedByRandom(MathHelper.TwoPi);
				int type = ModContent.Find<ModGore>("Everglow/UmbrellaTailThief_Gore_" + i).Type;
				Gore.NewGore(NPC.GetSource_Death(), NPC.Center, v0, type, NPC.scale);
			}
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		float drawOffsetY = NPC.gfxOffY;
		float rotation = NPC.rotation;
		if (!NPC.IsABestiaryIconDummy)
		{
			Vector2 checkFront = NPC.Bottom + new Vector2(40, 0);
			Vector2 checkBack = NPC.Bottom + new Vector2(-40, 0);
			int y0 = CheckSpaceDown_CanBeNeg(checkFront);
			int y1 = CheckSpaceDown_CanBeNeg(checkBack);
			checkFront.Y += y0;
			checkBack.Y += y1;
			drawOffsetY += (y0 + y1) * 0.25f;
			rotation = (checkFront - checkBack).ToRotationSafe();
		}
		Vector2 drawPos = NPC.Bottom + new Vector2(0, drawOffsetY) - screenPos;
		if (FlyTimer <= 0)
		{
			spriteBatch.Draw(ModAsset.UmbrellaTailThief.Value, drawPos, NPC.frame, drawColor, rotation, NPC.frame.Size() * new Vector2(0.5f, 1f), NPC.scale, NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
		}
		else
		{
			spriteBatch.Draw(ModAsset.UmbrellaTailThief_Fly.Value, drawPos, NPC.frame, drawColor, rotation, NPC.frame.Size() * new Vector2(0.5f, 1f), NPC.scale, NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
			spriteBatch.Draw(ModAsset.UmbrellaTailThief_Fly_Glow.Value, drawPos, NPC.frame, new Color(1f, 1f, 1f, 0), rotation, NPC.frame.Size() * new Vector2(0.5f, 1f), NPC.scale, NPC.spriteDirection == -1 ? SpriteEffects.None : SpriteEffects.FlipHorizontally, 0);
		}

		return false;
	}
}
