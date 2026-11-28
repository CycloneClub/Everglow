using Everglow.Yggdrasil.YggdrasilTown.Dusts;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class JellyBallNerveCrystal : ModTile
{
	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		TileID.Sets.NegatesFallDamage[Type] = true;
		TileID.Sets.ChecksForMerge[Type] = true;
		Main.tileMergeDirt[Type] = false;
		Main.tileLighted[Type] = true;

		Main.tileBlendAll[Type] = false;
		Main.tileBlockLight[Type] = false;
		Main.tileShine2[Type] = false;
		Main.tileMerge[Type][ModContent.TileType<JellyBallSecretion>()] = true;
		Main.tileMerge[Type][ModContent.TileType<JellyBallSecretion_Fresh>()] = true;

		DustType = ModContent.DustType<JellyBallNerveDust>();
		HitSound = SoundID.Shatter;

		AddMapEntry(new Color(166, 255, 255));
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) =>
		Main.dedServ || ModContent.GetInstance<JellyRipples>().PreDrawTile(i, j);

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		r = 0.75f;
		g = 1f;
		b = 1f;
		base.ModifyLight(i, j, ref r, ref g, ref b);
	}

	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		WorldGen.TileMergeAttempt(Type, ModContent.TileType<JellyBallNerve_Thin>(), ref up, ref down, ref left, ref right);
		WorldGen.TileMergeAttempt(Type, ModContent.TileType<JellyBallNerve>(), ref up, ref down, ref left, ref right);
		WorldGen.TileMergeAttempt(-2, ModContent.TileType<JellyBallSecretion>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}
}
