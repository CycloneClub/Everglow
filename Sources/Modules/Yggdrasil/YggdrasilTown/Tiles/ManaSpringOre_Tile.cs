using Everglow.Yggdrasil.YggdrasilTown.Dusts;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class ManaSpringOre_Tile : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		Main.tileMergeDirt[Type] = false;
		Main.tileBlendAll[Type] = false;
		Main.tileBlockLight[Type] = false;
		Main.tileShine2[Type] = false;
		Main.tileSpelunker[Type] = true;
		Main.tileMerge[ModContent.TileType<StoneScaleWood>()][Type] = true;
		Main.tileOreFinderPriority[Type] = 450;

		TileID.Sets.Ore[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;
		TileID.Sets.DrawsWalls[Type] = true;

		DustType = ModContent.DustType<ManaSpringOreDust>();
		MinPick = 90;
		HitSound = SoundID.Shimmer1;

		AddMapEntry(new Color(0, 149, 214), ModContent.GetInstance<Items.Materials.ManaSpringOre>().DisplayName);
	}

	public override bool CanExplode(int i, int j)
	{
		return false;
	}

	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		// Keep the host's transition frames while vanilla handles slopes, half blocks and variants.
		WorldGen.TileMergeAttempt(-2, ModContent.TileType<StoneScaleWood>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}
}
