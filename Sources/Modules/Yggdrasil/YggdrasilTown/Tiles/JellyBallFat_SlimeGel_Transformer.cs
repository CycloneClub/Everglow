using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.ID;
using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class JellyBallFat_SlimeGel_Transformer : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileFrameImportant[Type] = true;
		Main.tileLavaDeath[Type] = true;

		TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
		TileObjectData.newTile.Width = 3;
		TileObjectData.newTile.Height = 3;
		TileObjectData.newTile.Origin = new Point16(1, 2);
		TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 18 };
		TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.SolidTile | AnchorType.SolidWithTop | AnchorType.SolidSide, 3, 0);
		TileObjectData.addTile(Type);

		AddMapEntry(new Color(117, 140, 216));
	}

	public override bool RightClick(int i, int j)
	{
		if (Main.netMode == NetmodeID.Server)
		{
			return false;
		}

		Item heldItem = Main.LocalPlayer.HeldItem;
		int outputType;
		if (heldItem.type == ModContent.ItemType<JellyBallCube>())
		{
			outputType = ItemID.Gel;
		}
		else if (heldItem.type == ItemID.Gel)
		{
			outputType = ModContent.ItemType<JellyBallCube>();
		}
		else
		{
			return false;
		}

		if (heldItem.stack <= 0)
		{
			return false;
		}

		heldItem.stack--;
		if (heldItem.stack == 0)
		{
			heldItem.TurnToAir();
		}

		Main.LocalPlayer.QuickSpawnItem(null, outputType);
		return false;
	}
}
