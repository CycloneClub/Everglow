using Everglow.Yggdrasil.YggdrasilTown.Items.Miscs;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent.ObjectInteractions;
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

	public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) =>
		YggdrasilWorld.InYggdrasil && !Main.tile[i, j].IsActuated;

	public override void MouseOver(int i, int j)
	{
		if (Main.dedServ || !YggdrasilWorld.InYggdrasil || Main.tile[i, j].IsActuated)
		{
			return;
		}
		var player = Main.LocalPlayer;
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;
		player.cursorItemIconID = ModContent.ItemType<YggdrasilTownAccessCard_Silver>();
	}

	public override bool RightClick(int i, int j)
	{
		if (Main.netMode != NetmodeID.SinglePlayer || !YggdrasilWorld.InYggdrasil || Main.tile[i, j].IsActuated)
		{
			return false;
		}
		var player = Main.LocalPlayer;
		var position = new Point(i, j).ToWorldCoordinates();
		if (!player.HasItemInAnyInventory(ModContent.ItemType<YggdrasilTownAccessCard_Silver>())
			&& !player.HasItemInAnyInventory(ModContent.ItemType<YggdrasilTownAccessCard_Golden>())
			&& !player.HasItemInAnyInventory(ModContent.ItemType<YggdrasilTownAccessCard_Diamond>()))
		{
			SoundEngine.PlaySound(SoundID.MenuClose with { Pitch = -0.5f }, position);
			return false;
		}
		var top = new Point(i, j - Main.tile[i, j].TileFrameY / 18);
		if (!ModContent.GetInstance<KelpCurtainGateSystem>().TryOpen(top))
		{
			return false;
		}
		SoundEngine.PlaySound(SoundID.MenuTick with { Pitch = 0.5f }, position);
		SoundEngine.PlaySound(SoundID.Unlock, position);
		return true;
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		// 物块帧距仍为 18 像素，绘制时去掉每行的两像素间距。
		tileFrameY = (short)(tileFrameY / 18 * 16);
	}

	public override void DrawEffects(int i, int j, SpriteBatch spriteBatch, ref TileDrawInfo drawData)
	{
		int row = drawData.tileCache.TileFrameY / 18;
		float open = ModContent.GetInstance<KelpCurtainGateSystem>().OpenFraction(new Point(i, j - row));
		if (open > 0)
		{
			drawData.finalColor = new Color(drawData.tileLight.ToVector3() * (1f - 0.3f * open));
		}
		if (row == OpeningHeight / 2 && open < 1)
		{
			drawData.glowTexture = drawData.drawTexture;
			drawData.glowSourceRect = new Rectangle(18, 0, 16, 16);
			drawData.glowColor = Color.White * (1 - open);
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
		if (WorldGen.generatingWorld || !WorldGen.InWorld(i, j, 1))
		{
			return false;
		}

		int gate = ModContent.TileType<KelpCurtainAccessGate>();
		return (IsGate(i - 1) || IsGate(i + 1)) && YggdrasilWorld.InYggdrasil;

		bool IsGate(int x) => Main.tile[x, j] is { HasTile: true, IsActuated: false } tile && tile.TileType == gate;
	}
}
