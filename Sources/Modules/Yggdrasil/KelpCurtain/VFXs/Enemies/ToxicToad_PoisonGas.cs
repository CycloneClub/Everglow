namespace Everglow.Yggdrasil.KelpCurtain.VFXs.Enemies;

[Pipeline(typeof(ToxicToad_PoisonGasPipeline))]
public class ToxicToad_PoisonGas : Visual
{
	public override CodeLayer DrawLayer => CodeLayer.PostDrawDusts;

	public Vector2 Position;
	public Vector2 Velocity;
	public float[] ai;
	public float Timer;
	public float MaxTime;
	public float Scale;
	public float Rotation;

	public override void Update()
	{
		if (Position.X <= 320 || Position.X >= Main.maxTilesX * 16 - 320)
		{
			Timer = MaxTime;
			Active = false;
			return;
		}
		if (Position.Y <= 320 || Position.Y >= Main.maxTilesY * 16 - 320)
		{
			Timer = MaxTime;
			Active = false;
			return;
		}
		Position += Velocity;
		Velocity *= 0.96f;
		Timer++;
		if (Timer > MaxTime)
		{
			Active = false;
		}
		ai[0] += 0.003f;
	}

	public override void Draw()
	{
		var toCorner = new Vector2(0, Scale);
		var bars = new List<Vertex2D>();
		Color drawColor = new Color(125, 175, 49) * 0.95f;
		drawColor = Lighting.GetColor(Position.ToTileCoordinates(), drawColor);
		drawColor.A = (byte)(Timer / MaxTime * 255);
		Vector2 pos = Position;
		bars.Add(pos + toCorner.RotatedBy(Math.PI * 1 + Rotation) * Scale, drawColor, new Vector3(1, 0, 0 + ai[0]));
		bars.Add(pos + toCorner.RotatedBy(Math.PI * 0.5 + Rotation) * Scale, drawColor, new Vector3(0, 0, 0 + ai[0]));
		bars.Add(pos + toCorner.RotatedBy(Math.PI * 0 + Rotation) * Scale, drawColor, new Vector3(0, 1, 1 + ai[0]));

		bars.Add(pos + toCorner.RotatedBy(Math.PI * -0.5 + Rotation) * Scale, drawColor, new Vector3(1, 1, 1 + ai[0]));
		bars.Add(pos + toCorner.RotatedBy(Math.PI * 0 + Rotation) * Scale, drawColor, new Vector3(0, 1, 1 + ai[0]));
		bars.Add(pos + toCorner.RotatedBy(Math.PI * 1 + Rotation) * Scale, drawColor, new Vector3(1, 0, 0 + ai[0]));
		Ins.Batch.Draw(Commons.ModAsset.Noise_Flame_2.Value, bars, PrimitiveType.TriangleList);
	}
}
