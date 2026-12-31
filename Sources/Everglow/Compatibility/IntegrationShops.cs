using Everglow.Commons.Utilities;
using Everglow.Food.Items;
using Everglow.Myth;
using Everglow.Myth.LanternMoon.Items;
using Terraria;
using Terraria.ModLoader;

namespace Everglow.Compatibility;

public sealed class IntegrationShops : GlobalNPC
{
	public override void ModifyShop(NPCShop shop)
	{
		switch (shop.FullName)
		{
			// 普通商店只展示 39 件商品，按类别分配到 Brewer 的第 2、4、5 页。
			case "AlchemistNPCLite/Brewer/Mod/Calamity":
				AddStock(item => item.LocalizationCategory == LocalizationUtils.Categories.Potions);
				break;
			case "AlchemistNPCLite/Brewer/MorePotions/Atheria":
				AddStock(item => item is DrinkBase);
				break;
			case "AlchemistNPCLite/Brewer/UnuBattleRods/Tacklebox/Tremor":
				AddStock(item => item is FoodBase);
				break;
			case "Fargowiltas/Abominationn/Shop":
				int lamp = ModContent.ItemType<BloodLamp>();
				if (!shop.TryGetEntry(lamp, out _))
				{
					var lanternMoon = new Condition("Mods.Everglow.Integrations.Fargowiltas.DownedLanternGhostKing", () => DownedBossSystem.downedLanternGhostKing);
					shop.Add(new Item(lamp) { shopCustomPrice = Item.buyPrice(gold: 50) }, lanternMoon);
				}
				break;
		}

		void AddStock(Func<ModItem, bool> matches)
		{
			foreach (var content in Mod.GetContent<ModItem>().Where(matches))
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
}
