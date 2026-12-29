using Everglow.Myth.LanternMoon.Items;
using Everglow.Myth.LanternMoon.LanternCommon;
using ReLogic.Content;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.UI;

namespace Everglow.Myth.LanternMoon.NPCs;

public abstract class LanternMoonNPC : ModNPC
{
	// ByInfoElement 按实例匹配，所有入侵条目共用同一个标签。
	private static readonly InvasionTag Invasion = new();
	private static readonly Filters.ByInfoElement InvasionFilter = new(Invasion);
	private static readonly PortraitBackground InvasionBackground = new(new Color(112, 58, 85));
	private static readonly BestiaryPortraitBackgroundProviderPreferenceInfoElement BackgroundPreference = new(InvasionBackground);

	internal static readonly IBestiaryInfoElement DefaultBackground = new PortraitBackground(new Color(70, 55, 85));

	public LanternMoonInvasionEvent LanternMoon = ModContent.GetInstance<LanternMoonInvasionEvent>();

	public float LanternMoonScore = 1f;

	public float SpawnFrequencyInLanternMoon = 1f;

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		if (!database.Filters.Contains(InvasionFilter))
		{
			database.Register(InvasionFilter);
		}

		bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
		bestiaryEntry.Info.Add(Invasion);
		bestiaryEntry.Info.Add(InvasionBackground);
		bestiaryEntry.Info.Add(BackgroundPreference);
	}

	public override bool SpecialOnKill()
	{
		LanternMoon.AddPoint(LanternMoonScore);
		return base.SpecialOnKill();
	}

	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
		// 灯笼月普通敌怪独立掉落，暂按事件武器与消耗品的稀有度拟定。
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<LanternBombRemoteControl>(), 200));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FireCrackerLauncher>(), 100));
		npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<FireCracker>(), 10, 1, 3));

		if (LanternMoonScore >= 10f)
		{
			npcLoot.Add(new DropOneByOne(ItemID.Heart, new DropOneByOne.Parameters
			{
				ChanceNumerator = 1,
				ChanceDenominator = 1,
				MinimumStackPerChunkBase = 1,
				MaximumStackPerChunkBase = 1,
				MinimumItemDropsCount = 12,
				MaximumItemDropsCount = 15,
			}));
		}
	}

	// 只使用地表背景图，不添加地表生成条件。
	private sealed class PortraitBackground(Color color) : IBestiaryInfoElement, IBestiaryBackgroundImagePathAndColorProvider
	{
		public Asset<Texture2D> GetBackgroundImage() => Main.dedServ ? null : BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Biomes.Surface.GetBackgroundImage();

		public Color? GetBackgroundColor() => color;

		public UIElement ProvideUIElement(BestiaryUICollectionInfo info) => null;
	}

	private sealed class InvasionTag() : ModBiomeBestiaryInfoElement(ModIns.Mod, "Mods.Everglow.Bestiary.Invasions.LanternMoon", null, null, null), IProvideSearchFilterString
	{
		// 将 32×32 的事件图标缩放到图鉴标签的 30×30。
		public override UIElement GetFilterImage() => Main.dedServ ? null : new UIImage(ModAsset.LanternMoonIcon)
		{
			Width = StyleDimension.FromPixels(30),
			Height = StyleDimension.FromPixels(30),
			ScaleToFit = true,
			HAlign = 0.5f,
			VAlign = 0.5f,
		};

		string IProvideSearchFilterString.GetSearchString(ref BestiaryUICollectionInfo info) =>
			info.UnlockState == BestiaryEntryUnlockState.NotKnownAtAll_0 ? null : Language.GetTextValue(GetDisplayNameKey());
	}
}
