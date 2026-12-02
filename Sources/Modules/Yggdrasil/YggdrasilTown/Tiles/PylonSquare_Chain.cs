using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Yggdrasil.WorldGeneration;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class PylonSquare_Chain : BackgroundSlideBase
{
	public Point TileAnchor;

	public List<Point> BgTiles = [];

	public List<Rectangle> GlowFrames = [];

	public override bool AllowMultiple => true;

	public override void SetDefaults()
	{
		base.SetDefaults();
		Texture = ModAsset.PylonSquare_Chain.Value;
		Distance = 1;
		UseColorStyle = BackgroundColorStyle.TileMap;
		LayerPriority = 0;
		Shader = Effects.XClamp_YWrap_Shader;
	}

	public override void Draw()
	{
		var bars = new List<Vertex2D>();
		BackgroundHigherPerformanceHelper.Add_TileBgVertice(this, BgTiles, bars, 1);
		DrawVertexBackground(this, PrimitiveType.TriangleStrip, bars);
	}

	public override bool CanActive()
	{
		return TileUtils.SafeGetTile(TileAnchor).TileType == ModContent.TileType<YggdrasilCommandBlock>();
	}
}
