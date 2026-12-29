using Everglow.Yggdrasil.WorldGeneration;

namespace Everglow.Yggdrasil.YggdrasilTown.Items.Tools.Developer;

public class ResetTheYggdrasilTown : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Tools;

	public override void SetDefaults()
	{
		Item.width = 30;
		Item.height = 30;
		Item.useTurn = true;
		Item.useAnimation = 4;
		Item.useTime = 4;
		Item.autoReuse = false;
		Item.useStyle = ItemUseStyleID.Swing;
	}

	public override bool CanUseItem(Player player)
	{
		if (!YggdrasilWorld.InYggdrasil)
		{
			return false;
		}

		// A full reset replaces the loot too. Leaving chest fragments behind can
		// make tile framing recurse while the new structures are being placed.
		int top = YggdrasilTownGeneration.TownTop;
		for (int i = 0; i < Main.chest.Length; i++)
		{
			var chest = Main.chest[i];
			if (chest != null && chest.y >= top)
			{
				Chest.DestroyChestDirect(chest.x, chest.y, i);
			}
		}

		for (int x = 0; x < Main.maxTilesX; x++)
		{
			for (int y = top; y < Main.maxTilesY; y++)
			{
				Main.tile[x, y].ClearEverything();
			}
		}

		YggdrasilTownGeneration.BuildYggdrasilTown();
		return false;
	}
}
