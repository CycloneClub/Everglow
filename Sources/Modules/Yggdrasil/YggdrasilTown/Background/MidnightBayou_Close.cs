using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;

namespace Everglow.Yggdrasil.YggdrasilTown.Background;

public class MidnightBayou_Close : BackgroundSlideBase
{
	private const int CloudRange = 2000;
	private const float CloudFadeTime = 120f;
	private readonly List<Cloud> clouds = [];

	public override void SetDefaults()
	{
		base.SetDefaults();
		Texture = ModAsset.MidnightBayou_Close.Value;
		Distance = 6f;
		UseColorStyle = BackgroundColorStyle.White;
		Shader = Effects.XWrap_YClamp_Shader;

		// 初次进入时让云气与背景一同淡入，避免等待随机生成。
		clouds.Clear();
		for (int x = -CloudRange; x < CloudRange; x += 250)
		{
			AddCloud(x + Main.rand.Next(250), CloudFadeTime);
		}
	}

	public override bool CanActive()
	{
		return MidnightBayouBiome.InMidnightBayou(Main.screenPosition + new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f);
	}

	public override void FadeIn()
	{
		base.FadeIn();
		if (Main.rand.NextBool(15))
		{
			AddCloud(Main.rand.Next(-CloudRange, CloudRange));
		}
	}

	private void AddCloud(float x, float age = 0f)
	{
		clouds.Add(new Cloud
		{
			CloudTexture = Main.rand.Next(4) switch
			{
				0 => ModAsset.MidnightBayouBackgroundCloud_0.Value,
				1 => ModAsset.MidnightBayouBackgroundCloud_1.Value,
				2 => ModAsset.MidnightBayouBackgroundCloud_2.Value,
				_ => ModAsset.MidnightBayouBackgroundCloud_3.Value,
			},
			Position = new Vector2(x, Main.rand.NextFloat(-55, 55)),
			Scale = Main.rand.NextFloat(0.85f, 1.15f),
			Timer = age,
			MaxTime = Main.rand.NextFloat(300, 1500),
		});
	}

	public override void Update()
	{
		base.Update();

		// 天穹树可能长时间无风，云气仍有微弱漂移，不改变世界风速。
		float windSpeed = Main.windSpeedCurrent;
		float drift = MathF.CopySign(MathF.Max(MathF.Abs(windSpeed), 0.3f), windSpeed) * 0.6f;
		foreach (var cloud in clouds)
		{
			cloud.Position.X += drift;
			cloud.Timer++;
		}
		clouds.RemoveAll(cloud => cloud.Timer >= cloud.MaxTime);
	}

	private Vector2 GetCloudBandCenter(Vector2 screenPosition, Vector2 screenSize)
	{
		// 近景贴图中心在第 960 行，云带沿岸线分布在第 720～830 行。
		Vector2 halfScreen = screenSize * 0.5f;
		Vector2 center = halfScreen - (screenPosition + halfScreen - WorldAnchor) / Distance;
		center.Y -= 185f;

		// 小窗口里岸线会落到屏幕外。接近下沿时减缓纵向视差，避免云气钉在屏幕上。
		float parallaxThreshold = screenSize.Y - 180f;
		if (center.Y > parallaxThreshold)
		{
			center.Y = parallaxThreshold + (center.Y - parallaxThreshold) / 3f;
		}
		return center;
	}

	public override void Draw()
	{
		base.Draw();

		// 云气随近景贴图中心移动，在晶塔广场和锁链之前绘制。
		Vector2 center = GetCloudBandCenter(Main.screenPosition, new Vector2(Main.screenWidth, Main.screenHeight));
		foreach (var cloud in clouds)
		{
			cloud.Draw(center, Alpha);
		}
	}

	private sealed class Cloud
	{
		public Texture2D CloudTexture;
		public Vector2 Position;
		public float Timer;
		public float MaxTime;
		public float Scale;

		public void Draw(Vector2 center, float backgroundAlpha)
		{
			float fade = MathHelper.Clamp(Math.Min(Timer, MaxTime - Timer) / CloudFadeTime, 0f, 1f);
			Color color = new Color(1f, 1f, 1f, 0f) * (0.4f * fade * backgroundAlpha);
			Main.spriteBatch.Draw(CloudTexture, center + Position, null, color, 0, CloudTexture.Size() * 0.5f, Scale, SpriteEffects.None, 0);
		}
	}
}
