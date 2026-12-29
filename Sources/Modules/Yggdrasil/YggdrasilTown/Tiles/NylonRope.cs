using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class NylonRope : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileLighted[Type] = false;
		Main.tileFrameImportant[Type] = false;
		Main.tileSolidTop[Type] = false;
		Main.tileSolid[Type] = false;
		Main.tileNoAttach[Type] = true;
		Main.tileLavaDeath[Type] = true;
		Main.tileRope[Type] = true;
		DustType = DustID.Rope;
		MinPick = 0;

		AddMapEntry(new Color(99, 73, 49));
	}
}
