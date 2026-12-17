using Everglow.Yggdrasil.YggdrasilTown.Dusts;
using EldamberItem = Everglow.Yggdrasil.YggdrasilTown.Items.Materials.Eldamber;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class Eldamber : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileMergeDirt[Type] = false;
		Main.tileBlendAll[Type] = false;
		Main.tileBlockLight[Type] = false;
		Main.tileShine2[Type] = false;
		Main.tileSolid[Type] = true;
		Main.tileMerge[ModContent.TileType<StoneScaleWood>()][Type] = true;
		Main.tileOreFinderPriority[Type] = 280;

		DustType = ModContent.DustType<YggdrasilAmberDust>();
		MinPick = 0;
		HitSound = SoundID.Shimmer1;

		TileID.Sets.ChecksForMerge[Type] = true;
		TileID.Sets.DrawsWalls[Type] = true;

		AddMapEntry(new Color(198, 124, 19, 163), ModContent.GetInstance<EldamberItem>().DisplayName);
	}

	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		// Keep the host's transition frames while vanilla handles slopes, half blocks and variants.
		WorldGen.TileMergeAttempt(-2, ModContent.TileType<StoneScaleWood>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}
}
