using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;

namespace Everglow.Yggdrasil.YggdrasilTown.VFXs;

[Pipeline(typeof(WCSPipeline), typeof(BloomPipeline))]
public class JellyBallNutritionChargeRing : Visual
{
	public override CodeLayer DrawLayer => CodeLayer.PostDrawPlayers;

	public int Timer;

	public int MaxTime = YggdrasilPlayer.JellyBallNutritionTimerMax + 10;

	public Player Owner;

	public override void Update()
	{
		if (Owner is null || !Owner.active || Owner.dead)
		{
			Active = false;
			return;
		}
		YggdrasilPlayer yPlayer = Owner.GetModPlayer<YggdrasilPlayer>();
		if (yPlayer.JellyBallNutritionTimer <= 0)
		{
			if (Timer < YggdrasilPlayer.JellyBallNutritionTimerMax)
			{
				Timer = YggdrasilPlayer.JellyBallNutritionTimerMax;
			}
		}
		Timer++;
		if (Timer >= MaxTime)
		{
			Active = false;
			return;
		}
	}

	public override void Draw()
	{
		if (Owner is null || !Owner.active || Owner.dead)
		{
			Active = false;
			return;
		}
		float timeValue = Timer / 600f;
		float effectTimer = (float)Main.time * 0.03f;
		float fade = 1f;
		if (Timer < 10f)
		{
			fade = Timer / 10f;
		}
		if (Timer > MaxTime - 10f)
		{
			fade = (MaxTime - Timer) / 10f;
		}
		Texture2D texture = ModAsset.JellyBallNutritionChargeRing.Value;
		for (int h = 0; h < 50; h++)
		{
			float hValue = h / 50f;
			var color = new Color(0.1f, 0.1f, 1f, 0.5f);
			float dotScale = 0.5f;
			if (hValue < timeValue && Timer < 600)
			{
				color = Color.White;
				dotScale = 1f;
			}
			else if (hValue < timeValue + 1 / 50f && Timer < 600)
			{
				color = Color.Lerp(new Color(0.1f, 0.1f, 1f, 0.5f), Color.White, (timeValue + 1 / 50f - hValue) / 0.02f);
				dotScale = (timeValue + 1 / 50f - hValue) / 0.02f * 0.5f + 0.5f;
			}
			color *= fade;
			Ins.Batch.Draw(texture, Owner.Center + new Vector2(0, -75 + 8 * MathF.Sin(hValue * 10f * MathHelper.TwoPi + effectTimer) + 4 * MathF.Sin(hValue * 25f * MathHelper.TwoPi + effectTimer * 2) + (fade - 1f) * 60).RotatedBy(hValue * MathHelper.TwoPi), null, color, hValue * MathHelper.TwoPi, texture.Size() * 0.5f, dotScale, SpriteEffects.None);
		}
	}
}
