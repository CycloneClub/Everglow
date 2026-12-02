namespace Everglow.Yggdrasil.KelpCurtain.Tiles.DeathJadeLake.IRProbe;

public class IRVision_GlobalItem : GlobalItem
{
	public List<int> IR_Visualize_Item = new List<int>() { ItemID.Sunglasses, ItemID.AviatorSunglasses };

	public override bool InstancePerEntity => true;

	public override void UpdateAccessory(Item item, Player player, bool hideVisual)
	{
		if (IR_Visualize_Item.Contains(item.type))
		{
			player.GetModPlayer<VisionPlayer>().IR_Vision = true;
		}
	}

	public override void UpdateEquip(Item item, Player player)
	{
		if (IR_Visualize_Item.Contains(item.type))
		{
			player.GetModPlayer<VisionPlayer>().IR_Vision = true;
		}
	}

	public override void UpdateInventory(Item item, Player player)
	{
		if (IR_Visualize_Item.Contains(item.type))
		{
			player.GetModPlayer<VisionPlayer>().IR_Vision = true;
		}
	}
}

public class VisionPlayer : ModPlayer
{
	public bool IR_Vision = false;

	public override void ResetEffects()
	{
		IR_Vision = false;
	}
}
