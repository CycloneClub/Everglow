using Everglow.Commons.VFX.Scene;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

public class UltimateConvenientRackTree_Root : ModTile, ISceneTile
{
	public override void SetStaticDefaults()
	{
		Main.tileLighted[Type] = false;
		Main.tileFrameImportant[Type] = false;
		Main.tileSolidTop[Type] = false;
		Main.tileSolid[Type] = false;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = false;
		DustType = DustID.Rope;
		MinPick = int.MaxValue;
		AddMapEntry(new Color(99, 73, 49));
	}

	public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);
		if (fail || effectOnly || noItem || WorldGen.gen || Main.netMode == NetmodeID.MultiplayerClient)
		{
			return;
		}

		noItem = true;
		Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 16, 16, ModContent.ItemType<UltimateConvenientRackTree_Item>());
	}

	public void AddScene(int i, int j)
	{
		Tile tile = Main.tile[i, j];
		UltimateConvenientRackTree_Root_VFX scene = new UltimateConvenientRackTree_Root_VFX
		{
			Position = new Point(i, j).ToWorldCoordinates(),
			Active = true,
			OriginTilePos = new Point(i, j),
			OriginTileType = Type,
			MaxDiatanceOutOfScreen = float.PositiveInfinity,
			MaxReachTop = TileUtils.CheckSpaceUp(i, j - 1),
		};
		Ins.VFXManager.Add(scene);
	}

	public override bool RightClick(int i, int j)
	{
		Tile tile = Main.tile[i, j];
		if (tile.TileFrameY != 999)
		{
			tile.TileFrameY = 999;
			return true;
		}
		if (tile.TileFrameY == 999)
		{
			tile.TileFrameY = 0;
			return true;
		}
		return false;
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) => false;
}
