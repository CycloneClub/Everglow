using ReLogic.Graphics;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent;
using Terraria.ObjectData;

namespace Everglow.CagedDomain.Tiles.Escalator;

public class EscalatorIntroduce : ModTile
{
	public override void PostSetDefaults()
	{
		Main.tileSolid[Type] = false;
		Main.tileLavaDeath[Type] = false;
		Main.tileFrameImportant[Type] = true;
		TileObjectData.newTile.CopyFrom(TileObjectData.Style1x1);
		TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.None, 0, 0);
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.addTile(Type);
		DustType = DustID.WoodFurniture;
		AddMapEntry(new Color(153, 152, 151));
	}

	public override void NumDust(int i, int j, bool fail, ref int num)
	{
		num = 0;
	}

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch) => base.PreDraw(i, j, spriteBatch);

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		Player player = Main.LocalPlayer;
		float distance = Vector2.Distance(player.Center, new Vector2(i * 16 + 8, j * 16 + 8));
		if (distance < 240)
		{
			Vector2 zero = new Vector2(Main.offScreenRange);
			if (Main.drawToScreen)
			{
				zero = Vector2.Zero;
			}
			float fade = 1f;
			if (distance > 160)
			{
				fade = (240 - distance) / 80f;
			}
			string text = "Press ↑ to take the escalator\nPress ↓ to leave.";
			var font = FontAssets.ItemStack.Value;
			var origin = font.MeasureString(text) * 0.5f;
			spriteBatch.DrawString(font, text, new Point(i, j).ToWorldCoordinates() - Main.screenPosition + zero, Color.White * fade, 0, origin, 1f, SpriteEffects.None, 0);
		}
	}
}
