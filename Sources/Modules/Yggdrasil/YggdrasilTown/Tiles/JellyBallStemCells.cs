using Everglow.Yggdrasil.YggdrasilTown.Dusts;
using Everglow.Yggdrasil.YggdrasilTown.Liquids;
using Everglow.Yggdrasil.YggdrasilTown.NPCs;
using Everglow.Yggdrasil.YggdrasilTown.Projectiles.TileEffects;
using ModLiquidLib.ModLoader;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class JellyBallStemCells : ModTile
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

		DustType = ModContent.DustType<JellyBallGrease>();
		HitSound = SoundID.NPCHit1;

		AddMapEntry(new Color(173, 53, 204));
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		b = 0.4f;
		base.ModifyLight(i, j, ref r, ref g, ref b);
	}

	public override void ModifyFrameMerge(int i, int j, ref int up, ref int down, ref int left, ref int right, ref int upLeft, ref int upRight, ref int downLeft, ref int downRight)
	{
		WorldGen.TileMergeAttempt(Type, ModContent.TileType<JellyBallSecretion>(), ref up, ref down, ref left, ref right, ref upLeft, ref upRight, ref downLeft, ref downRight);
	}

	public override void RandomUpdate(int i, int j)
	{
		if (Main.rand.NextBool(2))
		{
			return;
		}
		Vector2 originPos = new Point(i, j - 1).ToWorldCoordinates();
		var topTile = TileUtils.SafeGetTile(i, j - 2);
		if (topTile.LiquidType != LiquidLoader.LiquidType<JellyBallNutritionLiquid>() || topTile.LiquidAmount == 0)
		{
			return;
		}
		if(Main.rand.NextBool(2))
		{
			Vector2 surface = originPos;
			for (int k = 0; k < 30; k++)
			{
				var tile = TileUtils.SafeGetTile(i, j - k - 2);
				if (tile.LiquidType != LiquidLoader.LiquidType<JellyBallNutritionLiquid>() || tile.LiquidAmount == 0)
				{
					surface = new Point(i, j - k - 3).ToWorldCoordinates();
					break;
				}
			}
			Dust d = Dust.NewDustDirect(surface + new Vector2(-20, -60), 40, 160, ModContent.DustType<TinyJellyball>());
			d.alpha = 255;
			d.scale = Main.rand.NextFloat(1.5f, 3f);
		}
		if (Main.rand.NextBool(16) && NPC.CountNPCS(ModContent.NPCType<JellyBall>()) < 32)
		{
			Vector2 surface = originPos;
			for (int k = 0; k < 30; k++)
			{
				var tile = TileUtils.SafeGetTile(i, j - k - 2);
				if (tile.LiquidType != LiquidLoader.LiquidType<JellyBallNutritionLiquid>() || tile.LiquidAmount == 0)
				{
					surface = new Point(i, j - k).ToWorldCoordinates();
					break;
				}
			}
			NPC npc = NPC.NewNPCDirect(WorldGen.GetItemSource_FromTileBreak(i, j), surface, ModContent.NPCType<JellyBall>());
		}
		if (!Main.rand.NextBool(16))
		{
			return;
		}
		Vector2 pos0 = originPos;
		Vector2 pos1 = originPos;
		Projectile proj = Projectile.NewProjectileDirect(WorldGen.GetProjectileSource_PlayerOrWires(i, j, true, Main.LocalPlayer), originPos, Vector2.zeroVector, ModContent.ProjectileType<JellyBallNutrition_Lightning>(), JellyBallNutrition_Lightning.BaseDamage, 1.5f, -1, Main.rand.NextFloat(30f));
		JellyBallNutrition_Lightning jBNL = proj.ModProjectile as JellyBallNutrition_Lightning;
		Vector2 dir = new Vector2(0, -4).RotatedByRandom(1.2f);
		if (jBNL is not null)
		{
			for (int k = 0; k < 320; k++)
			{
				pos0 += dir;
				var tile = TileUtils.SafeGetTile(pos0.ToTileCoordinates());
				if (tile.LiquidType != LiquidLoader.LiquidType<JellyBallNutritionLiquid>() || tile.LiquidAmount == 0 || (pos0.Y < pos0.Y + pos0.Y % 16 - tile.LiquidAmount / 16f && tile.LiquidAmount < 255))
				{
					pos0.Y += 4;
					break;
				}
			}
			for (int k = 0; k < 320; k++)
			{
				pos1 -= dir;
				var tile = TileUtils.SafeGetTile(pos1.ToTileCoordinates());
				if (tile.LiquidType != LiquidLoader.LiquidType<JellyBallNutritionLiquid>() || tile.LiquidAmount == 0 || (pos1.Y < pos1.Y + pos1.Y % 16 - tile.LiquidAmount / 16f && tile.LiquidAmount < 255))
				{
					pos1.Y += 4;
					break;
				}
			}
			jBNL.StartPos = pos0;
			jBNL.EndPos = pos1;
		}
	}
}
