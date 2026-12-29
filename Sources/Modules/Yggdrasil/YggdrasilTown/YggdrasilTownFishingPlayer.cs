using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Fishing;
using Everglow.Yggdrasil.YggdrasilTown.Items.Fishing.Trash;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown;

public class YggdrasilTownFishingPlayer : ModPlayer
{
	public override void CatchFish(FishingAttempt attempt, ref int itemDrop, ref int npcSpawn, ref AdvancedPopupRequest sonar, ref Vector2 sonarPosition)
	{
		if (!YggdrasilWorld.InYggdrasil || attempt.inLava || attempt.inHoney || npcSpawn > 0
			|| itemDrop <= ItemID.None || itemDrop >= ItemID.Count || itemDrop == attempt.questFish
			|| itemDrop is ItemID.JojaCola or ItemID.SpecularFish)
		{
			return;
		}

		if (attempt.heightLevel <= 1 && !attempt.crate && !attempt.rare && !attempt.veryrare && !attempt.legendary
			&& itemDrop is ItemID.Bass or ItemID.Salmon or ItemID.Damselfish
			&& Main.rand.NextBool(3, attempt.common && !attempt.uncommon ? 4 : 16))
		{
			itemDrop = ItemID.SpecularFish;
			sonar.Text = null;
			return;
		}

		bool inLampWood = Player.InModBiome<LampWoodForest>();
		bool inTwilight = Player.InModBiome<TwilightForsetAndRelic>();
		if (!inLampWood && !inTwilight && !Player.InModBiome<YggdrasilTownBiome>())
		{
			return;
		}

		bool protectedTier = attempt.veryrare || attempt.legendary;
		if (attempt.crate)
		{
			// 原版稀有度标记可以重叠，先沿用区域匣判定，再合并第一层的普通匣和困难模式匣。
			if (attempt.rare && !protectedTier)
			{
				itemDrop = inLampWood ? ModContent.ItemType<LampWoodCrate_Item>()
					: inTwilight ? ModContent.ItemType<TwilightCrate_Item>()
					: ModContent.ItemType<UrbanCrate_Item>();
			}
			else if (YggdrasilTownBiome.IsTownLayer(Player.Center)
				&& (itemDrop is ItemID.WoodenCrate or ItemID.IronCrate or ItemID.GoldenCrate || ItemID.Sets.IsFishingCrateHardmode[itemDrop]))
			{
				itemDrop = ModContent.ItemType<TownSupplyCrate_Item>();
			}
			else
			{
				return;
			}
		}
		else if (protectedTier)
		{
			return;
		}
		else if (itemDrop is ItemID.OldShoe or ItemID.TinCan or ItemID.FishingSeaweed)
		{
			if (inLampWood)
			{
				itemDrop = Main.rand.NextBool() ? ModContent.ItemType<WormEatenLampfruitHusk>() : ModContent.ItemType<TangledOldRope>();
			}
			else if (inTwilight)
			{
				itemDrop = Main.rand.NextBool() ? ModContent.ItemType<FadedRitualCloth>() : ModContent.ItemType<LeakyCrystalHusk>();
			}
			else
			{
				itemDrop = Main.rand.NextBool() ? ModContent.ItemType<CloggedPressureGauge>() : ModContent.ItemType<SoggyMenu>();
			}
		}
		else if (attempt.rare)
		{
			if (inLampWood)
			{
				itemDrop = Main.rand.NextBool() ? ModContent.ItemType<GuidyFish>() : ModContent.ItemType<DimmyFish>();
			}
			else if (inTwilight)
			{
				itemDrop = ModContent.ItemType<Duskfin>();
			}
			else
			{
				return;
			}
		}
		else if (attempt.uncommon)
		{
			itemDrop = ModContent.ItemType<Filefish>();
		}
		else if (attempt.common)
		{
			itemDrop = ModContent.ItemType<GrassCarp>();
		}
		else
		{
			return;
		}

		// 让原版声呐根据最终物品 ID 显示名称。
		sonar.Text = null;
	}
}
