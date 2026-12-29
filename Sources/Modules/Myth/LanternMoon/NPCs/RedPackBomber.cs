using Everglow.Myth.LanternMoon.Items.Banners;
using Terraria.GameContent;

namespace Everglow.Myth.LanternMoon.NPCs;

public class RedPackBomber : LanternMoonNPC
{
	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 3;
		Main.npcFrameCount[Type] = 4;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Scale = 0.68f, Position = new Vector2(0, -29), PortraitPositionYOverride = -23f };
	}

	public override void SetDefaults()
	{
		Banner = Type;
		BannerItem = ModContent.ItemType<RedPackBomberBanner>();
		NPC.damage = 100;
		NPC.lifeMax = 300;
		NPC.npcSlots = 14f;
		NPC.width = 62;
		NPC.height = 74;
		NPC.defense = 0;
		NPC.value = 4000;
		NPC.aiStyle = -1;
		NPC.knockBackResist = 0.6f;
		NPC.dontTakeDamage = false;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.HitSound = SoundID.NPCHit3;
	}

	private int a2 = 0;

	public override void FindFrame(int frameHeight)
	{
		NPC.frameCounter++;
		if (NPC.frameCounter >= 8)
		{
			NPC.frameCounter = 0;
			NPC.frame.Y += frameHeight;
			if (NPC.frame.Y >= frameHeight * Main.npcFrameCount[Type])
			{
				NPC.frame.Y = 0;
			}
		}
	}

	public override void AI()
	{
		NPC.TargetClosest(false);
		Player player = Main.player[NPC.target];
		NPC.rotation = NPC.velocity.X / 30f;
		a2 += 1;
		Vector2 v = player.Center + new Vector2((float)Math.Sin(a2 / 60f) * 1000f, (float)Math.Sin((a2 + 200) / 60f) * 50f - 300) - NPC.Center;
		if (NPC.velocity.Length() < 14f)
		{
			NPC.velocity += v.SafeNormalize(Vector2.Zero) * 0.5f;
		}

		NPC.velocity *= 0.96f;
		NPC.spriteDirection = NPC.velocity.X > 0 ? -1 : 1;
		if (Main.dayTime)
		{
			NPC.velocity.Y += 1;
		}
	}
}
