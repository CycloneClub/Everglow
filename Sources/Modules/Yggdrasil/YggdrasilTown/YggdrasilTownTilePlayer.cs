using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Items.Fishing;
using Everglow.Yggdrasil.YggdrasilTown.Items.Fishing.Trash;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown;

public class YggdrasilTownTilePlayer : ModPlayer
{
	public override bool CanUseItem(Item item)
	{
		if (YggdrasilTownCentralSystem.InYggdrasilTown(Player.Center))
		{
			if (item.createTile > -1 || item.pick > 0 || item.axe > 0 || item.hammer > 0)
			{
				return false;
			}
		}
		return base.CanUseItem(item);
	}

	public override bool? CanAutoReuseItem(Item item)
	{
		if (YggdrasilTownCentralSystem.InYggdrasilTown(Player.Center))
		{
			if (item.createTile > -1 || item.pick > 0 || item.axe > 0 || item.hammer > 0)
			{
				return false;
			}
		}
		return base.CanAutoReuseItem(item);
	}
}
