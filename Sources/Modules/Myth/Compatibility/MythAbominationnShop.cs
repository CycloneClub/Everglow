using Everglow.Myth.LanternMoon.Items;

namespace Everglow.Myth.Compatibility;

public sealed class MythAbominationnShop : GlobalNPC
{
	public override void ModifyShop(NPCShop shop)
	{
		// 血灯笼召唤整场事件，由 Abominationn 出售。
		if (shop.FullName != "Fargowiltas/Abominationn/Shop")
		{
			return;
		}

		int lamp = ModContent.ItemType<BloodLamp>();
		if (!shop.TryGetEntry(lamp, out _))
		{
			var lanternMoon = new Condition("Mods.Everglow.Integrations.Fargowiltas.DownedLanternGhostKing", () => DownedBossSystem.downedLanternGhostKing);
			shop.Add(new Item(lamp) { shopCustomPrice = Item.buyPrice(gold: 50) }, lanternMoon);
		}
	}
}
