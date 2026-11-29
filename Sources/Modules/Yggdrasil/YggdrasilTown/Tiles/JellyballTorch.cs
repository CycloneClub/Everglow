using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Dusts;
using Terraria.GameContent.Drawing;
using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class JellyballTorch : ModTile
{
	public override void SetStaticDefaults()
	{
		AddMapEntry(new Color(69, 36, 78), ModContent.GetInstance<Items.Placeables.JellyballTorch_Item>().DisplayName);
		// Properties
		Main.tileLighted[Type] = true;
		Main.tileFrameImportant[Type] = true;
		Main.tileSolid[Type] = false;
		Main.tileNoAttach[Type] = true;
		Main.tileNoFail[Type] = true;
		Main.tileWaterDeath[Type] = true;
		TileID.Sets.FramesOnKillWall[Type] = true;
		TileID.Sets.DisableSmartCursor[Type] = true;
		TileID.Sets.DisableSmartInteract[Type] = true;
		TileID.Sets.Torch[Type] = true;

		DustType = ModContent.DustType<JellyballTorchDust>();
		AdjTiles = new int[] { TileID.Torches };

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsTorch);

		TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Torches, 0));

		TileObjectData.newSubTile.CopyFrom(TileObjectData.newTile);
		TileObjectData.newSubTile.LinkedAlternates = true;
		TileObjectData.addSubTile(1);

		TileObjectData.addTile(Type);
	}

	public override void MouseOver(int i, int j)
	{
		Player player = Main.LocalPlayer;
		player.noThrow = 2;
		player.cursorItemIconEnabled = true;

		// We can determine the item to show on the cursor by getting the tile style and looking up the corresponding item drop.
		int style = TileObjectData.GetTileStyle(Main.tile[i, j]);
		player.cursorItemIconID = TileLoader.GetItemDropFromTypeAndStyle(Type, style);
	}

	public override float GetTorchLuck(Player player)
	{
		bool inJellyBallHotbedBiome = player.InModBiome<JellyBallHotbedBiome>();
		return inJellyBallHotbedBiome ? 1f : -0.1f;
	}

	public override void NumDust(int i, int j, bool fail, ref int num) => num = Main.rand.Next(1, 3);

	public override void NearbyEffects(int i, int j, bool closer)
	{
		Tile tile = Main.tile[i, j];
		if (tile.TileFrameX < 54)
		{
			int frequency = 15;
			if (!Main.gamePaused && Main.instance.IsActive && (!Lighting.UpdateEveryFrame || Main.rand.NextBool(4)) && Main.rand.NextBool(frequency))
			{
				Vector2 dustPos = new Point(i, j).ToWorldCoordinates() - new Vector2(8);
				Vector2 origin = new Vector2(9, 11);
				if (tile.TileFrameX > 0)
				{
					origin = new Vector2(11, 7);
				}
				dustPos += origin;
				Dust dust = Dust.NewDustDirect(dustPos - new Vector2(5), 0, 0, ModContent.DustType<JellyballTorchDust>());
				dust.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
				dust.frame = new Rectangle(Main.rand.Next(3) * 10, 0, 10, 10);
				dust.alpha = 0;
				dust.scale = Main.rand.NextFloat(0.95f, 2.25f);
			}
		}
	}

	public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
	{
		Tile tile = Main.tile[i, j];

		// If the torch is on
		if (tile.TileFrameX < 66)
		{
			r = 0f;
			g = 0.3f;
			b = 1.5f;
		}
	}

	public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
	{
		// This code slightly lowers the draw position if there is a solid tile above, so the flame doesn't overlap that tile. Terraria torches do this same logic.
		offsetY = 0;

		if (WorldGen.SolidTile(i, j - 1))
		{
			offsetY = 4;
		}
	}

	public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
	{
		var tile = Main.tile[i, j];

		if (!TileDrawing.IsVisible(tile))
		{
			return;
		}

		// The following code draws multiple flames on top our placed torch.
		int offsetY = 0;

		if (WorldGen.SolidTile(i, j - 1))
		{
			offsetY = 4;
		}

		var zero = new Vector2(Main.offScreenRange, Main.offScreenRange);

		if (Main.drawToScreen)
		{
			zero = Vector2.Zero;
		}

		var color = new Color(1f, 1f, 1f, 0.6f);
		int width = 20;
		int height = 20;
		int frameX = tile.TileFrameX;
		int frameY = tile.TileFrameY;

		float value = TileUtils.GetFixedRandomNumber(i, j) / 128f * MathHelper.TwoPi;
		value = MathF.Sin(value + (float)Main.time * 0.6f) * 0.15f + 1f;
		Vector2 scale = new Vector2(value, 1f / value);
		Vector2 drawPos = new Point(i, j).ToWorldCoordinates() - Main.screenPosition + zero + new Vector2((16f - width) * 0.5f, -offsetY) + new Vector2(1f);
		spriteBatch.Draw(ModAsset.JellyballTorch_Flame.Value, drawPos, new Rectangle(frameX, frameY + 22, width, height), Color.White, 0f, new Vector2(9), scale, SpriteEffects.None, 0f);
		spriteBatch.Draw(ModAsset.JellyballTorch_Flame.Value, drawPos, new Rectangle(frameX, frameY, width, height), color, 0f, new Vector2(9), scale, SpriteEffects.None, 0f);
	}
}
