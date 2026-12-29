using Everglow.Myth.Common;
using Everglow.Myth.TheFirefly.Dusts;
using Terraria;
using Terraria.GameContent;

namespace Everglow.Myth.TheFirefly.NPCs;

public class LittleFireBulb : ModNPC
{
	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 1;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new()
		{
			Scale = 0.85f,
			Position = new Vector2(0, -34),
			PortraitScale = 1.25f,
			PortraitPositionYOverride = -54f,
		};
	}

	public override void SetDefaults()
	{
		SpawnModBiomes = [ModContent.GetInstance<FireflyBiome>().Type];
		NPC.damage = 0;
		NPC.width = 32;
		NPC.height = 32;
		NPC.defense = 0;
		NPC.lifeMax = 1;
		NPC.knockBackResist = 1f;
		NPC.value = Item.buyPrice(0, 0, 0, 0);
		NPC.color = new Color(0, 0, 0, 0);
		NPC.alpha = 0;
		NPC.boss = false;
		NPC.lavaImmune = true;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.behindTiles = true;

		NPC.dontTakeDamage = true;
		NPC.aiStyle = -1;
	}

	private bool hitT = false;
	private bool ini = false;
	private float maxL = 0;
	private Vector2 staCen = Vector2.Zero;

	public override void AI()
	{
		if (!ini)
		{
			int MaxxL = 400;
			for (int Dy = 5; Dy < 400; Dy++)
			{
				if (Collision.SolidCollision(NPC.Center + new Vector2(0 - 5, 20 + Dy - 5), 10, 10))
				{
					MaxxL = Dy;
					break;
				}
			}
			NPC.velocity = new Vector2(0, 1);
			maxL = Main.rand.Next(4, MaxxL);
			ini = true;
			staCen = NPC.Center;
		}
		Vector2 TOCen = staCen - NPC.Center;
		if (!hitT)
		{
			if (NPC.Center.Y - staCen.Y < maxL)
			{
				if (Collision.SolidCollision(NPC.position - Vector2.One * 5f + NPC.velocity * 10, 10, 10))
				{
					NPC.velocity *= 0.96f;
					if (NPC.velocity.Length() < 0.05f)
					{
						NPC.velocity *= 0;
						maxL = NPC.Center.Y - staCen.Y;
						hitT = true;
					}
				}
			}
			else
			{
				NPC.velocity *= 0.99f;
				if (NPC.velocity.Length() < 0.05f)
				{
					NPC.velocity *= 0;
					maxL = NPC.Center.Y - staCen.Y;
					hitT = true;
				}
			}
		}
		else
		{
			NPC.noTileCollide = false;
			NPC.dontTakeDamage = false;
			Vector2 direction = TOCen.SafeNormalize(Vector2.Zero);
			float pull = maxL > 0 ? NPC.velocity.LengthSquared() / maxL : 0f;
			NPC.velocity += direction * pull;
			NPC.velocity += new Vector2(0, 0.35f);
			NPC.velocity += direction * (TOCen.Length() - maxL) * 0.01f;
			if (NPC.velocity.Length() > 1f)
			{
				NPC.velocity -= NPC.velocity * 0.01f;
			}
		}
		NPC.rotation = (float)(Math.Atan2(TOCen.Y, TOCen.X) + Math.PI / 2d);
		Lighting.AddLight((int)(NPC.Center.X / 16), (int)(NPC.Center.Y / 16 - 1), 0, 0.1f, 0.8f);
	}

	// Failed attempt to try to spawn Little Fire Bulbs on the biome roof only ~Setnour6
	// public override int SpawnNPC(int tileX, int tileY)
	// {
	//    MothLand mothLand = ModContent.GetInstance<MothLand>(); // 联机应该没问题。
	//    SpawnNPC(mothLand.fireflyCenterX, mothLand.fireflyCenterY * 100);
	//    return base.SpawnNPC(mothLand.fireflyCenterX, tileY);
	// }
	// public override float SpawnChance(NPCSpawnInfo spawnInfo)
	// {
	//    FireflyBiome FireflyBiome = ModContent.GetInstance<FireflyBiome>();
	//    if (!FireflyBiome.IsBiomeActive(Main.LocalPlayer))
	//    {
	//        return 0f;
	//    }
	//    return 2f;
	// }
	private int hitCount = 0;

	public override void HitEffect(NPC.HitInfo hit)
	{
		if (NPC.life <= 0)
		{
			NPC.life = 1;
			NPC.active = true;
			hitCount++;
			if (hitCount >= 2 + Main.rand.Next(2, 5)) // Attempted random hit count criteria. ~Setnour6
			{
				for (int y = 0; y < 30; y += 3)
				{
					int index = Dust.NewDust(NPC.Center + new Vector2(0, Main.rand.NextFloat(48f)).RotatedByRandom(3.1415926 * 2), 0, 0, ModContent.DustType<BlueGlow>(), 0f, 0f, 100, default, Main.rand.NextFloat(0.9f, 4.2f));
					Main.dust[index].noGravity = true;
					Main.dust[index].velocity = new Vector2(0, Main.rand.NextFloat(1.8f, 2.5f)).RotatedByRandom(Math.PI * 2d);
				}
				NPC.active = false;
				return;
			}
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		Texture2D texture = TextureAssets.Npc[Type].Value;
		Texture2D glow = ModAsset.LittleFireBulb_Glow.Value;
		SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Vector2 center = NPC.Center - screenPos;
		Color glowColor = new Color(255, 255, 255, 0);
		if (NPC.IsABestiaryIconDummy)
		{
			Vector2 anchor = new Vector2(texture.Width * 0.5f, 0);
			spriteBatch.Draw(texture, center, null, drawColor, 0f, anchor, NPC.scale, effects, 0f);
			spriteBatch.Draw(glow, center, null, glowColor, 0f, anchor, NPC.scale, effects, 0f);
			return false;
		}

		Vector2 origin = new Vector2(16, 32);
		spriteBatch.Draw(texture, staCen - screenPos + new Vector2(0, 24), new Rectangle(0, 0, 32, 8), drawColor, 0f, origin, NPC.scale, effects, 0f);
		spriteBatch.Draw(texture, center, new Rectangle(0, 32, 32, 30), drawColor, NPC.rotation, origin, NPC.scale, effects, 0f);
		spriteBatch.Draw(glow, center, new Rectangle(0, 32, 32, 32), glowColor, NPC.rotation, origin, NPC.scale, effects, 0f);

		Vector2 point = NPC.Center;
		for (int i = 1; i < 200; i++)
		{
			Vector2 toAnchor = staCen - point;
			if (toAnchor.LengthSquared() < 24 * 24)
			{
				break;
			}

			point += toAnchor.SafeNormalize(Vector2.Zero) * 6;
			Color color = Lighting.GetColor(point.ToTileCoordinates());
			spriteBatch.Draw(texture, point - screenPos, new Rectangle(0, 10, 32, 6), color, NPC.rotation, origin, NPC.scale, effects, 0f);
		}
		return false;
	}
}
