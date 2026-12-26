using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.KelpCurtain.Background;
using Everglow.Yggdrasil.WorldGeneration;
using SubworldLibrary;

namespace Everglow.Yggdrasil.KelpCurtain;

public class KelpCurtainBiome : ModBiome
{
	public override int Music => YggdrasilContent.QuickMusic(ModAsset.KelpCurtainBGM_Path);

	public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

	public override string BestiaryIcon => ModAsset.KelpCurtainIcon_Mod;

	public override string MapBackground => ModAsset.KelpCurtain_MapBackground_Mod;

	public override ModWaterStyle WaterStyle => ModContent.GetInstance<Water.KelpCurtainWaterStyle>();

	public override bool IsBiomeActive(Player player) => IsKelpCurtainLayer(player);

	public static bool IsKelpCurtainLayer(Player player)
	{
		if (SubworldSystem.IsActive<YggdrasilWorld>())
		{
			if (player.Center.Y > Main.maxTilesY * 0.72f * 16 && player.Center.Y < YggdrasilWorldGeneration.Layer1To2BoundaryY * 16)
			{
				if (player.Center.X >= FindClosestStratumBoundPointX(player.Center.Y / 16f) * 16)
				{
					return true;
				}
			}
		}
		return false;
	}

	public float FindClosestStratumBoundPointX(Player player) => FindClosestStratumBoundPointX(player.Center.Y / 16f);

	public static float FindClosestStratumBoundPointX(float checkTileY)
	{
		float minY = float.MaxValue;
		int currentX = -1;
		foreach (var position in YggdrasilWorldGeneration.Layer2To3Boundary.Value)
		{
			var point = position.ToPoint();
			float deltaY = MathF.Abs(point.Y - checkTileY);
			if (deltaY < minY)
			{
				minY = deltaY;
				currentX = point.X;
			}
		}
		return currentX;
	}

	public override void OnInBiome(Player player)
	{
		YggdrasilEnvironmentLightManager.LightingScene = YggdrasilScene.KelpCurtain;
		Vector2 biomeCenter = new Vector2(9000, 157000);
		BackgroundSystem bgSystem = ModContent.GetInstance<BackgroundSystem>();

		KelpCurtainSky kelpCurtainSky = new KelpCurtainSky();
		kelpCurtainSky.WorldAnchor = biomeCenter;
		bgSystem.AddBackgroundSlide(kelpCurtainSky);

		KelpCurtainFar kelpCurtainFar = new KelpCurtainFar();
		kelpCurtainFar.WorldAnchor = biomeCenter;
		bgSystem.AddBackgroundSlide(kelpCurtainFar);

		KelpCurtainMiddle kelpCurtainMiddle = new KelpCurtainMiddle();
		kelpCurtainMiddle.WorldAnchor = biomeCenter;
		bgSystem.AddBackgroundSlide(kelpCurtainMiddle);

		KelpCurtainMiddleClose kelpCurtainMiddleClose = new KelpCurtainMiddleClose();
		kelpCurtainMiddleClose.WorldAnchor = biomeCenter;
		bgSystem.AddBackgroundSlide(kelpCurtainMiddleClose);

		KelpCurtainClose kelpCurtainClose = new KelpCurtainClose();
		kelpCurtainClose.WorldAnchor = biomeCenter;
		bgSystem.AddBackgroundSlide(kelpCurtainClose);
	}
}
