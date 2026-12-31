using Everglow.Commons.Compatibility;
using Everglow.Food.Items;

namespace Everglow.Food.Compatibility;

public sealed class FoodAlchemistNPCLiteShop : GlobalNPC
{
	public override void ModifyShop(NPCShop shop)
	{
		// 普通商店只展示 39 件商品，把饮料和食物分配到 Brewer 的第 4、5 页。
		switch (shop.FullName)
		{
			case "AlchemistNPCLite/Brewer/MorePotions/Atheria":
				AlchemistNPCLiteShop.AddStock(Mod, shop, item => item is DrinkBase);
				break;
			case "AlchemistNPCLite/Brewer/UnuBattleRods/Tacklebox/Tremor":
				AlchemistNPCLiteShop.AddStock(Mod, shop, item => item is FoodBase);
				break;
		}
	}
}
