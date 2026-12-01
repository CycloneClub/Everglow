using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Yggdrasil.WorldGeneration;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest;

public class GreenRelicCentralWall : BackgroundSlideBase
{
	public List<Point> BgTiles;

	public override void SetDefaults()
	{
		base.SetDefaults();
		var center = YggdrasilTownGeneration.TwilightRelicCenter;
		WorldAnchor = center.ToWorldCoordinates();
		BgTiles = TileUtils.GetAABBAreaOfTile((int)center.X - 24, (int)center.Y - 98, 47, 245);
		Texture = ModAsset.GreenRelicCentralWall.Value;
		Distance = 1f;
		UseColorStyle = BackgroundColorStyle.TileMap;
		LayerPriority = 2;
		Shader = Effects.XClamp_YWrap_Shader;
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Draw()
	{
		var bars = new List<Vertex2D>();
		BackgroundHigherPerformanceHelper.Add_TileBgVertice(this, BgTiles, bars);
		DrawVertexBackground(this, PrimitiveType.TriangleStrip, bars);
	}

	public override bool CanActive() => IsCameraInRange();

	internal static bool IsCameraInRange()
	{
		var screenCenter = Main.screenPosition + new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
		return Vector2.DistanceSquared(new Point(Main.maxTilesX / 2, 20000).ToWorldCoordinates(), screenCenter) < 5000f * 5000f;
	}
}
