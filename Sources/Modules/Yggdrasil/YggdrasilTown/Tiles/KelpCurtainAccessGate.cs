using Everglow.Commons.VFX.Scene;
using Everglow.Yggdrasil.YggdrasilTown.Items.Miscs;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class KelpCurtainAccessGate : ModTile, ISceneTile
{
	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		Main.tileMergeDirt[Type] = true;
		Main.tileBlockLight[Type] = false;
		AddMapEntry(Color.Black);
		MinPick = int.MaxValue;
	}

	public override void NumDust(int i, int j, bool fail, ref int num) => num = 0;

	public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

	public override bool CanExplode(int i, int j) => false;

	public override void MouseOver(int i, int j)
	{
		string text = "[i:" + ModContent.ItemType<YggdrasilTownAccessCard_Silver>() + "]";
		Main.instance.MouseText(text, ItemRarityID.White);
	}

	public override bool RightClick(int i, int j)
	{
		Tile tile = TileUtils.SafeGetTile(i, j);
		tile.TileFrameY = 768;
		return base.RightClick(i, j);
	}

	public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak)
	{
		noBreak = true;
		resetFrame = false;
		return base.TileFrame(i, j, ref resetFrame, ref noBreak);
	}

	public void AddScene(int i, int j)
	{
		KelpCurtainAccessGate_VFX kCAGV = new KelpCurtainAccessGate_VFX()
		{
			Active = true,
			Visible = true,
			Texture = ModAsset.KelpCurtainAccessGate_VFX.Value,
			OpeningTimeMax = 30,
			OpeningTimer = 30,
			OriginTilePos = new Point(i, j),
			OriginTileType = Type,
			Direction = 1,
			Position = new Point(i, j).ToWorldCoordinates(),
		};
		Ins.VFXManager.Add(kCAGV);
	}
}
