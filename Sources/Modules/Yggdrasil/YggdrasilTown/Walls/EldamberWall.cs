namespace Everglow.Yggdrasil.YggdrasilTown.Walls;

public class EldamberWall : ModWall
{
	public override void SetStaticDefaults()
	{
		Main.wallHouse[Type] = true;
		DustType = DustID.WoodFurniture;
		AddMapEntry(new Color(91, 38, 0));
	}

	public override bool CanExplode(int i, int j)
	{
		return false;
	}
}
