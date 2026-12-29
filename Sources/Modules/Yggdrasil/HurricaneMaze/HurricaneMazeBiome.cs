using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.HurricaneMaze.Background;

namespace Everglow.Yggdrasil.HurricaneMaze;

public class HurricaneMazeBiome : ModBiome
{
	public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

	public override string BestiaryIcon => ModAsset.HurricaneMazeIcon_Mod;

	public override string MapBackground => "Everglow/Yggdrasil/HurricaneMaze/Backgrounds/HurricaneMaze_MapBackground";

	public override ModWaterStyle WaterStyle => ModContent.GetInstance<Water.HurricaneMazeWaterStyle>();

	public override bool IsBiomeActive(Player player)
	{
		return HurricaneMazeBackground.BiomeActive();
	}
}
