using System.Diagnostics;
using Everglow.Commons.Graphics;

namespace Everglow.Yggdrasil.YggdrasilTown.VFXs;

[Pipeline(typeof(WCSPipeline))]
public class EldamberStickyDust : Visual
{
	public override CodeLayer DrawLayer => CodeLayer.PostDrawDusts;

	public Vector2 Position;
	public Vector2 Velocity;
	public float[] ai;
	public int Style;
	public float Timer;
	public float MaxTime;
	public float Scale;
	public float Rotation;

	public override void Update()
	{
		Position += Velocity;
		Velocity *= 0.9f;
		Velocity.Y += 0.15f;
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
		if (Collision.IsWorldPointSolid(Position))
		{
			Velocity *= 0;
		}

		Timer++;
		if (Timer > MaxTime)
		{
			Active = false;
			return;
		}
		GradientColor colorG = new GradientColor();
		colorG.colorList.Add((new Color(1f, 1f, 0.9f, 1), 0f));
		colorG.colorList.Add((new Color(0.8f, 0.6f, 0.15f, 0.9f), 0.07f));
		colorG.colorList.Add((new Color(0.5f, 0.3f, 0f, 0.7f), 0.4f));
		colorG.colorList.Add((new Color(0.2f, 0.1f, 0f, 0.5f), 0.7f));
		colorG.colorList.Add((new Color(0f, 0f, 0f, 0f), 1f));
		float process = Timer / MaxTime;
		Vector3 lightColorV3 = colorG.GetColor(process).ToVector3();
		Lighting.AddLight(Position, lightColorV3);
	}

	public override void Draw()
	{
		Texture2D tex = ModAsset.EldamberStickyDust.Value;
		Rectangle frame = new Rectangle(0, Style * 9, 8, 9);
		GradientColor colorG = new GradientColor();
		colorG.colorList.Add((new Color(1f, 1f, 0.9f, 1), 0f));
		colorG.colorList.Add((new Color(0.8f, 0.6f, 0.15f, 0.9f), 0.07f));
		colorG.colorList.Add((new Color(0.5f, 0.3f, 0f, 0.7f), 0.4f));
		colorG.colorList.Add((new Color(0.2f, 0.1f, 0f, 0.5f), 0.7f));
		colorG.colorList.Add((new Color(0f, 0f, 0f, 0f), 1f));
		float process = Timer / MaxTime;

		Ins.Batch.Draw(tex, Position, frame, colorG.GetColor(process), Rotation, frame.Size() * 0.5f, Scale, SpriteEffects.None);
	}
}
