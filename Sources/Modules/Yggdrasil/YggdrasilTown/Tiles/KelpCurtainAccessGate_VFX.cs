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
	private readonly List<Vertex2D> strip = [];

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
		// 在物块中心采光，视野外多取一格用于边缘插值。
		Point first = Main.Camera.ScaledPosition.ToTileCoordinates();
		Point last = (Main.Camera.ScaledPosition + Main.Camera.ScaledSize).ToTileCoordinates();
		int left = Math.Max(Area.Left / 16, first.X) - 1;
		int right = Math.Min((Area.Right + Margin) / 16, last.X + 1);
		int top = Math.Max((Area.Top - Margin) / 16, first.Y) - 1;
		int bottom = Math.Min((Area.Bottom + Margin) / 16, last.Y + 1);
		if (left >= right || top >= bottom)
		{
			return;
		}

		byte density = (byte)(RemainingTicks * 255 / FadeTicks);
		strip.Clear();
		for (int x = left; x <= right; x++)
		{
			strip.Add(default);
			strip.Add(Sample(x, top));
		}
		for (int y = top + 1; y <= bottom; y++)
		{
			// 上一条带的下沿就是当前条带的上沿。
			for (int x = left; x <= right; x++)
			{
				int i = (x - left) * 2;
				strip[i] = strip[i + 1];
				strip[i + 1] = Sample(x, y);
			}
			Ins.Batch.Draw(TextureAssets.MagicPixel.Value, strip, PrimitiveType.TriangleStrip);
		}

		Vertex2D Sample(int x, int y)
		{
			Vector2 position = new Point(x, y).ToWorldCoordinates();
			Color light = Lighting.GetColor(x, y);
			light.A = density;
			return new Vertex2D(position, light, new Vector3(position.X - Area.X, position.Y - Area.Y, Area.Width));
		}
	}
}
