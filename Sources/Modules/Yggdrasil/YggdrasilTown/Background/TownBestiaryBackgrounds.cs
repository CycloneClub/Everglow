using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.NPCs;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.KingJellyBall;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.SquamousShell;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.TownNPCs;
using ReLogic.Content;
using Terraria.GameContent.Bestiary;
using Terraria.UI;

namespace Everglow.Yggdrasil.YggdrasilTown.Background;

[Autoload(Side = ModSide.Client)]
public sealed class TownBestiaryBackgrounds : GlobalNPC
{
	public override bool AppliesToEntity(NPC entity, bool lateInstantiation) => entity.ModNPC is
		CrimsonSpell or DarkGlimmeringRods or ShadowstrikeCaterpillar or WhisperingGhost
		or AncientPhantom_Bow or AncientPhantom_Magic or AncientPhantom_Sheild or AncientPhantom_Spear
		or CrystalCell or CrystalCell_Small or EucaLeafy
		or JellyBall or GiantJellyBall or KingJellyBall
		or CarapaceCaterpillar or CyanOreBeetle or RockElemental or Herm or SquamousShell;

	public override void SetBestiary(NPC npc, BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		var info = bestiaryEntry.Info;
		var lampWood = ModContent.GetInstance<LampWoodForest>().ModBiomeBestiaryInfoElement;
		if (info.Contains(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime) && info.Remove(lampWood))
		{
			// NightTime supplies a surface image and tint. Both are taken from the last provider.
			info.Add(lampWood);
		}
		else if (info.Contains(ModContent.GetInstance<TwilightForsetAndRelic>().ModBiomeBestiaryInfoElement))
		{
			// Outside the central relic, only the sky and the two forest foreground layers are active.
			info.Add(new Backdrop(() => ModAsset.TwilightSky, ModContent.GetInstance<TwilightForsetAndRelic>().BackgroundColor));
			info.Add(new Layer(() => ModAsset.TwilightVeryClose, 1f));
			info.Add(new Layer(() => ModAsset.TwilightVeryClose_Glow, 2f, Color.White));
		}
		else if (npc.ModNPC is JellyBall or GiantJellyBall or KingJellyBall)
		{
			info.Add(new Backdrop(() => ModAsset.JellyBallHotbed_Far, ModContent.GetInstance<JellyBallHotbedBiome>().BackgroundColor));
			info.Add(new Layer(() => ModAsset.JellyBallHotbed_Close, 1f));
		}
		else if (info.Contains(ModContent.GetInstance<TangledSubmineBiome>().ModBiomeBestiaryInfoElement))
		{
			info.Add(new Backdrop(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Caverns.GetBackgroundImage, ModContent.GetInstance<TangledSubmineBiome>().BackgroundColor));
		}
		else if (npc.ModNPC is SquamousShell)
		{
			info.Add(new Backdrop(() => ModAsset.StoneCageOfChallengesSky, Color.White));
			info.Add(new Layer(() => ModAsset.StoneCageOfChallengesFar, 1f));
			info.Add(new Layer(() => ModAsset.StoneCageOfChallengesMiddle, 2f));
			info.Add(new Layer(() => ModAsset.StoneCageOfChallengesClose, 3f));
			info.Add(new Layer(() => ModAsset.StoneCageOfChallengesClose2, 4f));
		}
	}

	// ModBiome.BackgroundPath only accepts 115x65 textures. The portrait UI can scale the actual biome layers.
	private sealed class Backdrop(Func<Asset<Texture2D>> image, Color? color) : IBestiaryInfoElement, IBestiaryBackgroundImagePathAndColorProvider
	{
		public Asset<Texture2D> GetBackgroundImage() => image();

		public Color? GetBackgroundColor() => color;

		public UIElement ProvideUIElement(BestiaryUICollectionInfo info) => null;
	}

	private sealed class Layer(Func<Asset<Texture2D>> image, float priority, Color? color = null) : IBestiaryInfoElement, IBestiaryBackgroundOverlayAndColorProvider
	{
		public float DisplayPriority => priority;

		public Asset<Texture2D> GetBackgroundOverlayImage() => image();

		public Color? GetBackgroundOverlayColor() => color;

		public UIElement ProvideUIElement(BestiaryUICollectionInfo info) => null;
	}
}
