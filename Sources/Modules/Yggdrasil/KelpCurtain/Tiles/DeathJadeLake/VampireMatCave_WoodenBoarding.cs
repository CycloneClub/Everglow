using Everglow.Yggdrasil.KelpCurtain.Dusts;

namespace Everglow.Yggdrasil.KelpCurtain.Tiles.DeathJadeLake;

public class VampireMatCave_WoodenBoarding : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		DustType = ModContent.DustType<VampireMatCave_WoodenBoarding_Dust>();
		AddMapEntry(new Color(63, 44, 44));
	}
}
