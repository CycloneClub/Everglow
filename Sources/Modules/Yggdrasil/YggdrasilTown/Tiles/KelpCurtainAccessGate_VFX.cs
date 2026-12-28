using Terraria.GameContent;
using static Everglow.Yggdrasil.WorldGeneration.KelpCurtainGeneration;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class KelpCurtainGateFogPipeline : WCSPipeline
{
	public override void Load() => effect = ModAsset.KelpCurtainAccessGate_Fog;

	public override void BeginRender()
	{
		effect.Value.Parameters["uNoise"].SetValue(Commons.ModAsset.Noise_RGB_Perlin.Value);
		effect.Value.Parameters["uTime"].SetValue((float)Main.timeForVisualEffects / 60f);
		effect.Value.Parameters["uHeight"].SetValue(KelpCurtainAccessGate_VFX.PassageFogHeight * 16f);
		base.BeginRender();
	}
}

[Pipeline(typeof(KelpCurtainGateFogPipeline))]
public class KelpCurtainAccessGate_VFX : Visual
{
	internal const int PassageFogHeight = PassageWallOffset + ShaftFloorOffset - 2 * BlackRockMinThickness;
	internal const int Margin = 64;
	internal const int FadeTicks = 24;
	private readonly Vertex2D[] quad = new Vertex2D[4];

	internal Rectangle Area { get; init; }

	internal int RemainingTicks { get; set; } = FadeTicks;

	public override CodeLayer DrawLayer => CodeLayer.PostDrawTiles;

	internal static Rectangle GetPassageFogBounds(Point gate, Point entrance)
	{
		// 取黑岩中心线向内的最小厚度，云边可以稍微漫上岩壁。
		int left = gate.X + 1;
		int right = entrance.X + PassageLength + ShaftWallOffset - BlackRockMinThickness;
		int top = entrance.Y - PassageWallOffset + BlackRockMinThickness;
		return new Rectangle(left * 16, top * 16, (right - left) * 16, PassageFogHeight * 16);
	}

	public override void Draw()
	{
		// 仅向上、下和右侧预留云边，整片雾交给世界坐标管线按镜头缩放裁剪。
		float density = RemainingTicks / (float)FadeTicks;
		quad[0] = Corner(Area.Left, Area.Top - Margin);
		quad[1] = Corner(Area.Right + Margin, Area.Top - Margin);
		quad[2] = Corner(Area.Left, Area.Bottom + Margin);
		quad[3] = Corner(Area.Right + Margin, Area.Bottom + Margin);
		Ins.Batch.Draw(TextureAssets.MagicPixel.Value, quad, PrimitiveType.TriangleStrip);

		Vertex2D Corner(int x, int y) => new(new Vector2(x, y), new Color(0f, 0f, 0f, density), new Vector3(x - Area.X, y - Area.Y, Area.Width));
	}
}
