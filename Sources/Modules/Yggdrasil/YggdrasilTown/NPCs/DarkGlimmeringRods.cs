using Everglow.Yggdrasil.Common.UniqueEnemiesTemplates;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Materials;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables.Banners;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;

namespace Everglow.Yggdrasil.YggdrasilTown.NPCs;

public class DarkGlimmeringRods : FlyingRod
{
	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 3;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Scale = 0.34f, PortraitScale = 0.92f };
		Main.npcFrameCount[NPC.type] = 8;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
	}

	public override void SetDefaults()
	{
		base.SetDefaults();
		SpawnModBiomes = [ModContent.GetInstance<LampWoodForest>().Type];
		BannerItem = ModContent.ItemType<DarkGlimmeringRodsBanner>();

		NPC.lifeMax = 120;
		NPC.damage = 18;
		NPC.defense = 8;
		NPC.value = Item.buyPrice(silver: 1);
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
}
