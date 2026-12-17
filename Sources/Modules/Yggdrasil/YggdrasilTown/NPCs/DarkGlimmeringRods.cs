using Everglow.Commons.Utilities;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Banners;
using Terraria.GameContent.Bestiary;
using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;

namespace Everglow.Yggdrasil.YggdrasilTown.NPCs;

public class DarkGlimmeringRods : ModNPC
{
	public override void SetStaticDefaults()
	{
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Scale = 0.34f, PortraitScale = 0.92f };
		Main.npcFrameCount[NPC.type] = 8;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.Add(ModContent.GetInstance<LampWoodForest>().ModBiomeBestiaryInfoElement);
		bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
		bestiaryEntry.Info.Add(new FlavorTextBestiaryInfoElement(LocalizationUtils.GetHabitatLocalizationKey("LampWoodNight")));
	}

	public override void SetDefaults()
	{
		Banner = Type;
		BannerItem = ModContent.ItemType<DarkGlimmeringRodsBanner>();
		NPC.width = 40;
		NPC.height = 40;
		NPC.lifeMax = 120;
		NPC.damage = 18;
		NPC.defense = 8;
		NPC.value = Item.buyPrice(silver: 1);
		NPC.friendly = false;
		NPC.aiStyle = -1;
		NPC.knockBackResist = 0.2f;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		NPC.noGravity = true;
	}

	public int BodyLength = 20;
	public Vector2 TargetPos = Vector2.zeroVector;

	public override void OnSpawn(IEntitySource source)
	{
		NPC.scale = Main.rand.NextFloat(0.85f, 1.15f);
		NPC.lifeMax = (int)(NPC.lifeMax * NPC.scale);
		NPC.life = NPC.lifeMax;
		BodyLength = Main.rand.Next(14, 26);
		TargetPos = NPC.Center + new Vector2(Main.rand.Next(-210, 210), Main.rand.Next(-210, -50));
	}

	public override void AI()
	{
		float timeValue = (float)(Main.time * 0.014f);
		NPC.TargetClosest();
		Player player = Main.player[NPC.target];
		if (NPC.life < NPC.lifeMax)
		{
			TargetPos = player.Center;
		}
		NPC.velocity *= 0.97f;
		NPC.rotation = MathF.Log(MathF.Abs(NPC.velocity.X) + 1) * 0.2f * NPC.direction * 0.05f + NPC.rotation * 0.95f;
		Vector2 aimTarget = TargetPos + new Vector2(210f * MathF.Sin(timeValue * 2 + NPC.whoAmI) * NPC.scale, -50f + 30f * MathF.Sin(timeValue * 0.15f + NPC.whoAmI));
		Vector2 toAim = aimTarget - NPC.Center - NPC.velocity;
		if (toAim.Length() > 50)
		{
			NPC.velocity += Vector2.Normalize(toAim) * 0.15f * NPC.scale;
		}
	}

	public override void OnKill()
	{
		for (int f = 0; f < 2; f++)
		{
			Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)), NPC.velocity + new Vector2(0, Main.rand.NextFloat(0f, 3f)).RotatedByRandom(MathHelper.TwoPi), ModContent.Find<ModGore>("Everglow/DarkGlimmeringRods_Gore0").Type, NPC.scale);
			Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)), NPC.velocity + new Vector2(0, Main.rand.NextFloat(0f, 3f)).RotatedByRandom(MathHelper.TwoPi), ModContent.Find<ModGore>("Everglow/DarkGlimmeringRods_Gore1").Type, NPC.scale);
			Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)), NPC.velocity + new Vector2(0, Main.rand.NextFloat(0f, 3f)).RotatedByRandom(MathHelper.TwoPi), ModContent.Find<ModGore>("Everglow/DarkGlimmeringRods_Gore2").Type, NPC.scale);
		}
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<AuburnRodSkeleton>(), 8));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<RodWing>(), 1, 3, 6));
	}

	public override void FindFrame(int frameHeight)
	{
		NPC.frameCounter = (NPC.frameCounter + 1) % Main.npcFrameCount[Type];
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		Texture2D wings = ModAsset.DarkGlimmeringRods.Value;
		Vector2 axis = NPC.rotation.ToRotationVector2();
		Vector2 joint = NPC.Center - screenPos + axis * (BodyLength * 3.75f * NPC.scale);
		int rows = Main.npcFrameCount[Type];
		for (int i = 0; i < BodyLength; i++)
		{
			float scale = NPC.scale * (0.5f + 0.5f * MathF.Sin(i * MathHelper.Pi / BodyLength));
			int row = ((int)NPC.frameCounter + i) % rows;
			Rectangle frame = wings.Frame(1, rows, 0, row);
			spriteBatch.Draw(wings, joint, frame, drawColor, NPC.rotation, frame.Size() * 0.5f, scale * 40f / frame.Width, SpriteEffects.None, 0f);
			joint -= axis * (10f * scale);
		}
		return false;
	}
}
