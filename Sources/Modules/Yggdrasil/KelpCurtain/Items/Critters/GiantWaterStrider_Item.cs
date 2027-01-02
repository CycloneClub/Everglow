using Everglow.Yggdrasil.KelpCurtain.NPCs.DeathJadeLake;

namespace Everglow.Yggdrasil.KelpCurtain.Items.Critters;

public class GiantWaterStrider_Item : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Critters;

	public override void SetStaticDefaults()
	{
		Item.ResearchUnlockCount = 5;
	}

	public override void SetDefaults()
	{
		Item.width = 30;
		Item.height = 20;

		Item.maxStack = Item.CommonMaxStack;
		Item.rare = ItemRarityID.Green;
		Item.value = Item.buyPrice(0, 0, 30);

		Item.consumable = true;
		Item.bait = 15;
		Item.makeNPC = ModContent.NPCType<GiantWaterStrider>();

		Item.useStyle = ItemUseStyleID.Swing;
		Item.autoReuse = true;
		Item.useTurn = true;
		Item.useAnimation = 25;
		Item.useTime = 25;
		Item.noUseGraphic = true;
	}

	public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
	{
		itemGroup = ContentSamples.CreativeHelper.ItemGroup.Critters;
	}
}
