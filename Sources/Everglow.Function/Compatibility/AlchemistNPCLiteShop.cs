using Everglow.Commons.Utilities;

namespace Everglow.Commons.Compatibility;

public sealed class AlchemistNPCLiteShop : GlobalNPC
{
	public override void ModifyShop(NPCShop shop)
	{
		// 第 2 页收录所有已加载模块的药水，不依赖 Food 模块。
		if (shop.FullName == "AlchemistNPCLite/Brewer/Mod/Calamity")
		{
			AddStock(Mod, shop, item => item.LocalizationCategory == LocalizationUtils.Categories.Potions);
		}
	}

	public static void AddStock(Mod mod, NPCShop shop, Func<ModItem, bool> matches)
	{
		foreach (var content in mod.GetContent<ModItem>().Where(matches))
		{
			if (shop.TryGetEntry(content.Type, out _))
			{
				continue;
			}

			// Brewer 的药水折扣和价格倍率只调整 shopCustomPrice。
			var item = new Item(content.Type);
			item.shopCustomPrice = item.value;
			shop.Add(item);
		}
	}
}
