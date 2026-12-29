using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Commons.Mechanics.EliminateLight;
using Everglow.Commons.Utilities;
using Everglow.Yggdrasil.WorldGeneration;
using Terraria.GameContent;
using Terraria.Graphics;

namespace Everglow.Yggdrasil.YggdrasilTown.Background;

public sealed class TangledSubmineBackground : BackgroundSlideBase
{
	// 原版普通洞穴的岩层循环贴图，左右各有一格供视差采样的留边。
	private const int CavernRockBackground = 69;

	// YggdrasilTown_01_517x274：街面以下，从模板左缘到首个非石鳞木方块的宽度。
	// 连续相同的行合并成一段；底部整行岩层与模板下方的矿道相接。
	private static readonly (int StartRow, int Width)[] MineUnderTown =
	[
		(163, 38), (164, 35), (165, 48), (166, 37), (167, 39), (168, 40),
		(169, 39), (170, 54), (171, 47), (172, 49), (173, 61), (174, 65),
		(175, 177), (195, 194), (209, 116), (211, 169), (229, 377), (242, 375), (257, 517),
	];

	public override void SetDefaults()
	{
		LayerPriority = 2;
		Main.instance.LoadBackground(CavernRockBackground);
		Texture = TextureAssets.Background[CavernRockBackground].Value;
	}

	private static Rectangle GetViewTiles()
	{
		Point first = Main.Camera.ScaledPosition.ToTileCoordinates();
		Point last = (Main.Camera.ScaledPosition + Main.Camera.ScaledSize).ToTileCoordinates();
		return new Rectangle(first.X, first.Y, last.X - first.X + 1, last.Y - first.Y + 1);
	}

	internal static Rectangle GetVisibleMineBounds()
	{
		Rectangle view = GetViewTiles();
		// Include off-screen light sources whose daylight could propagate into the viewport.
		view.Inflate(Lighting.OffScreenTiles, Lighting.OffScreenTiles);
		return Rectangle.Intersect(view, YggdrasilTownGeneration.GetMineBounds(Main.maxTilesX, Main.maxTilesY));
	}

	public override bool CanActive() => YggdrasilWorld.InYggdrasil && !GetVisibleMineBounds().IsEmpty;

	public override void Draw()
	{
		if (!YggdrasilWorld.InYggdrasil)
		{
			return;
		}
		Rectangle bounds = GetVisibleMineBounds();
		if (bounds.IsEmpty)
		{
			return;
		}
		var state = GraphicsUtils.GetState(Main.spriteBatch).Value;
		Main.spriteBatch.End();
		Main.tileBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.None, RasterizerState.CullNone, null, Main.Transform);
		DrawMine(bounds, GetViewTiles());
		Main.tileBatch.End();
		Main.spriteBatch.Begin(state);
	}

	private void DrawMine(Rectangle bounds, Rectangle view)
	{
		Rectangle town = YggdrasilTownGeneration.GetMineTownBounds();
		if (bounds.Intersects(town))
		{
			for (int i = 0; i < MineUnderTown.Length; i++)
			{
				var (startRow, width) = MineUnderTown[i];
				int endRow = i + 1 < MineUnderTown.Length ? MineUnderTown[i + 1].StartRow : town.Height;
				var rock = new Rectangle(town.Left, town.Top + startRow, width, endRow - startRow);
				var visible = Rectangle.Intersect(bounds, rock);
				if (!visible.IsEmpty)
				{
					DrawStrip(visible.Left, visible.Right, visible.Top, visible.Bottom, view);
				}
			}
		}
		for (int x = bounds.Left; x < bounds.Right;)
		{
			int top = Math.Max(bounds.Top, YggdrasilTownGeneration.GetFirstMineRow(x));
			bool overlapsTown = x >= town.Left && x < town.Right;
			int endX = x + 1;
			int limit = x < town.Left ? town.Left : overlapsTown ? town.Right : bounds.Right;
			while (endX < Math.Min(limit, bounds.Right) && Math.Max(bounds.Top, YggdrasilTownGeneration.GetFirstMineRow(endX)) == top)
			{
				endX++;
			}
			if (overlapsTown)
			{
				DrawStrip(x, endX, top, Math.Min(town.Top, bounds.Bottom), view);
				DrawStrip(x, endX, Math.Max(top, town.Bottom), bounds.Bottom, view);
			}
			else
			{
				DrawStrip(x, endX, top, bounds.Bottom, view);
			}
			x = endX;
		}
	}

	private void DrawStrip(int left, int right, int top, int bottom, Rectangle view)
	{
		if (top >= bottom)
		{
			return;
		}
		EliminateLightManager.AddRectangleXXYY(left, top, right, bottom);
		var visible = Rectangle.Intersect(view, new Rectangle(left, top, right - left, bottom - top));
		if (visible.IsEmpty)
		{
			return;
		}
		Vector2 position = visible.TopLeft() * 16 - Main.screenPosition;
		Main.tileBatch.Draw(TextureAssets.MagicPixel.Value, new Vector4(position, visible.Width * 16, visible.Height * 16), new Rectangle(0, 0, 1, 1), Color.Black);
		int columns = (Texture.Width - 32) / 16;
		int rows = Texture.Height / 16;
		if (columns <= 0 || rows <= 0)
		{
			return;
		}
		for (int y = visible.Top; y < visible.Bottom; y++)
		{
			for (int x = visible.Left; x < visible.Right; x++)
			{
				if (!Main.WallLightAt(x, y))
				{
					continue;
				}
				Lighting.GetCornerColors(x, y, out VertexColors light, 1f);
				var source = new Rectangle(16 + x % columns * 16, y % rows * 16, 16, 16);
				Main.tileBatch.Draw(Texture, new Vector2(x * 16, y * 16) - Main.screenPosition, source, light, Vector2.Zero, 1f, SpriteEffects.None);
			}
		}
	}
}
