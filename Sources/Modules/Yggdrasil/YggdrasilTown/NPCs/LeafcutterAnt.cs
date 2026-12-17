using Everglow.Commons.Utilities;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Banners;
using Terraria.GameContent.Bestiary;
using Everglow.Yggdrasil.Common;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown.NPCs;

public class LeafcutterAnt : ModNPC
{
	public override void SetStaticDefaults()
	{
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Velocity = 1f, Scale = 0.65f };
		Main.npcFrameCount[NPC.type] = 5;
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
		BannerItem = ModContent.ItemType<LeafcutterAntBanner>();
		NPC.width = 50;
		NPC.height = 30;
		NPC.lifeMax = 65;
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

	public override void FindFrame(int frameHeight)
	{
		switch (NPC.ai[0])
		{
			case 0:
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
				else if (NPC.frameCounter < 32)
				{
					NPC.frame.Y = frameHeight * 4;
				}
				else
				{
					NPC.frameCounter = 0;
				}
				break;
			case 1:
				NPC.frameCounter = 0;
				if (NPC.ai[1] < 10f)
				{
					NPC.frame.Y = frameHeight * 5;
				}
				else if (NPC.ai[1] < 20f)
				{
					NPC.frame.Y = frameHeight * 6;
				}
				else
				{
					NPC.frame.Y = frameHeight * 7;
				}
				break;
			case 5:
				NPC.frameCounter = 0;
				if (NPC.ai[1] < 10f)
				{
					NPC.frame.Y = frameHeight * 7;
				}
				else if (NPC.ai[1] < 20)
				{
					NPC.frame.Y = frameHeight * 6;
				}
				else
				{
					NPC.frame.Y = frameHeight * 5;
				}
				break;
			default:
				NPC.frameCounter = 0;
				NPC.frame.Y = frameHeight * 7;
				break;
		}
	}

	public override void AI()
	{
		NPC.type = NPCID.WalkingAntlion;
		NPC.AI_003_Fighters();
		NPC.type = ModContent.NPCType<LeafcutterAnt>();
	}

	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
	{
		target.AddBuff(BuffID.Poisoned, 600);
	}

	public override void OnSpawn(IEntitySource source)
	{
		NPC.scale = Main.rand.NextFloat(0.75f, 0.9f);
	}

	public override void OnKill()
	{
		for (int i = 0; i < 5; i++)
		{
			Vector2 v0 = new Vector2(0, Main.rand.NextFloat(0, 6f)).RotatedByRandom(MathHelper.TwoPi);
			int type = ModContent.Find<ModGore>("Everglow/LeafcutterAnt_Gore" + i).Type;
			Gore.NewGore(NPC.GetSource_Death(), NPC.Center, v0, type, NPC.scale);
		}
	}

	// TODO: 添加切叶蚁的掉落物。
}
