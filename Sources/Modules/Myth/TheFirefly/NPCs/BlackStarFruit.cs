using Everglow.Myth.TheFirefly.Projectiles;
using Terraria.DataStructures;
using Terraria.GameContent;

namespace Everglow.Myth.TheFirefly.NPCs;

public class BlackStarFruit : ModNPC
{
	private float entityLightTime = 1f;
	private Vector2[] vectorRotationPosition = new Vector2[12];
	private float[] floatLightPosition = new float[12];

	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 1;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Scale = 0.8f, PortraitScale = 1.2f };
	}

	public override void SetDefaults()
	{
		SpawnModBiomes = [ModContent.GetInstance<FireflyBiome>().Type];
		NPC.damage = 0;
		NPC.width = 40;
		NPC.height = 40;
		NPC.defense = 0;
		NPC.lifeMax = 1;
		NPC.knockBackResist = 0f;
		NPC.value = Item.buyPrice(0, 0, 0, 0);
		NPC.color = new Color(0, 0, 0, 0);
		NPC.alpha = 0;
		NPC.lavaImmune = true;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.behindTiles = true;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		NPC.aiStyle = -1;
	}

	public override void OnSpawn(IEntitySource source)
	{
		NPC.position.Y -= 35f;
		NPC.position.X += Main.rand.NextFloat(-16, 16);
		foreach (var npc in Main.npc)
		{
			if (npc.active && npc.type == Type && npc.whoAmI != NPC.whoAmI)
			{
				if ((npc.Center - NPC.Center).Length() < 200)
				{
					NPC.active = false;
					return;
				}
			}
		}
	}

	public override float SpawnChance(NPCSpawnInfo spawnInfo)
	{
		FireflyBiome fireflyBiome = ModContent.GetInstance<FireflyBiome>();
		if (!fireflyBiome.IsBiomeActive(Main.LocalPlayer))
		{
			return 0f;
		}

		return 0.5f;
	}

	public override void AI()
	{
		NPC.dontTakeDamage = false;
		NPC.velocity = new Vector2(0, (float)Math.Sin(Main.time / 50f + NPC.Center.X + NPC.whoAmI) * 0.25f);
		entityLightTime = Math.Min(1f, (float)(NPC.frameCounter + 1) * 0.01f);
		Lighting.AddLight(NPC.Center, 0, 0.1f, 0.8f);
	}

	public override void HitEffect(NPC.HitInfo hit)
	{
		Projectile.NewProjectileDirect(NPC.GetSource_FromAI(), NPC.Center, Vector2.zeroVector, ModContent.ProjectileType<FruitBomb>(), 50, 3, owner: Main.netMode == NetmodeID.SinglePlayer ? Main.myPlayer : Main.maxPlayers).npcProj = true;
	}

	public override void FindFrame(int frameHeight)
	{
		for (int i = 0; i < floatLightPosition.Length; i++)
		{
			floatLightPosition[i] *= 0.98f;
			if (NPC.frameCounter == 0 || entityLightTime <= 0.2f)
			{
				vectorRotationPosition[i] = (Random.Shared.NextSingle() * MathHelper.TwoPi).ToRotationVector2() * 24;
				floatLightPosition[i] = Random.Shared.NextSingle();
			}
			if (floatLightPosition[i] < 0.07f)
			{
				floatLightPosition[i] = 1f;
				vectorRotationPosition[i] = (Random.Shared.NextSingle() * MathHelper.TwoPi).ToRotationVector2() * 20;
			}
		}
		NPC.frameCounter++;
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		SpriteEffects effects = NPC.spriteDirection == 1 ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
		Texture2D fruit = TextureAssets.Npc[Type].Value;
		Texture2D shell = ModAsset.Lightball.Value;
		Texture2D light = ModAsset.BlackStarFruitLight.Value;
		Vector2 center = NPC.Center - screenPos;
		Color color = new Color(10, 83, 110, 0);
		float pulseScale = 0.025f * (float)(4 + Math.Sin(NPC.frameCounter / 15d + NPC.position.X / 36d)) * NPC.scale;
		spriteBatch.Draw(fruit, center, null, color, NPC.rotation, fruit.Size() * 0.5f, pulseScale, effects, 0f);
		spriteBatch.Draw(shell, center, null, color, NPC.rotation, shell.Size() * 0.5f, pulseScale, effects, 0f);
		for (int i = 0; i < floatLightPosition.Length; i++)
		{
			float distance = floatLightPosition[i];
			Vector2 offset = vectorRotationPosition[i] * distance * entityLightTime;
			float intensity = 1 - distance;
			float scale = 1.2f * entityLightTime * intensity * NPC.scale;
			spriteBatch.Draw(light, center + offset * NPC.scale, null, new Color(intensity, intensity, intensity, 0), NPC.rotation, light.Size() * 0.5f, scale, effects, 0f);
		}
		return false;
	}

	public override bool? CanBeHitByProjectile(Projectile projectile)
	{
		if (projectile.type == ModContent.ProjectileType<FruitBomb>())
		{
			return false;
		}
		return base.CanBeHitByProjectile(projectile);
	}
}
