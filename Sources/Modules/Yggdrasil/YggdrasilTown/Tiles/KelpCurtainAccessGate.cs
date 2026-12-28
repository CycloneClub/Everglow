using Terraria.DataStructures;
using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class KelpCurtainAccessGate : ModTile
{
	// 门本身是 1 × 5 的多格物块，第一帧就在顶板下方。
	internal const int OpeningHeight = 5;

	// 图集左侧是没有菱形的连续门体，右侧是独立的菱形。
	public override string Texture => ModAsset.KelpCurtainAccessGate_VFX_Mod;

	public override void SetStaticDefaults()
	{
		Main.tileSolid[Type] = true;
		Main.tileFrameImportant[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1xX);
		TileObjectData.newTile.Height = OpeningHeight;
		TileObjectData.newTile.Origin = new Point16(0, OpeningHeight - 1);
		TileObjectData.newTile.CoordinateHeights = [16, 16, 16, 16, 16];
		TileObjectData.addTile(Type);
		Main.tileBlockLight[Type] = false;
		AddMapEntry(Color.Black);
		MinPick = int.MaxValue;
	}

	public override void NumDust(int i, int j, bool fail, ref int num) => num = 0;

	public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

	public override bool CanExplode(int i, int j) => false;

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		// 物块帧距仍为 18 像素，绘制时去掉每行的两像素间距。
		tileFrameY = (short)(tileFrameY / 18 * 16);
	}

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
	{
		// 保留门体轮廓，按环境光压暗到约七成，避免叠加原版致动器的暗化。
		if (drawData.tileCache.IsActuated)
		{
			drawData.finalColor = new Color(drawData.tileLight.ToVector3() * 0.7f);
		}
		else if (!YggdrasilWorldSystem.DownedSquamousShell && drawData.tileCache.TileFrameY == OpeningHeight / 2 * 18)
		{
			drawData.glowTexture = drawData.drawTexture;
			drawData.glowSourceRect = new Rectangle(18, 0, 16, 16);
			drawData.glowColor = Color.White;
		}
	}
}

// 锁定时，门左右各留一列净空，避免用平台楼梯穿门。
public class KelpCurtainGateProtection : GlobalTile
{
	// tML 的方块替换也会检查目标位置能否放置。
	public override bool CanPlace(int i, int j, int type) => !IsProtected(i, j);

	public override bool CanKillTile(int i, int j, int type, ref bool blockDamaged) => !IsProtected(i, j);

	public override bool CanExplode(int i, int j, int type) => !IsProtected(i, j);

	private static bool IsProtected(int i, int j)
	{
		if (WorldGen.generatingWorld || YggdrasilWorldSystem.DownedSquamousShell || !WorldGen.InWorld(i, j, 1))
		{
			return false;
		}

		int gate = ModContent.TileType<KelpCurtainAccessGate>();
		return (IsGate(i - 1) || IsGate(i + 1)) && YggdrasilWorld.InYggdrasil;

		bool IsGate(int x) => Main.tile[x, j] is { HasTile: true, IsActuated: false } tile && tile.TileType == gate;
	}
}
