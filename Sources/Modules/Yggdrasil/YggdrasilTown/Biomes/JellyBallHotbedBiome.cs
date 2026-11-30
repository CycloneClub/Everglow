using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.YggdrasilTown.Dusts;
using Spine;

namespace Everglow.Yggdrasil.YggdrasilTown.Biomes;

public class JellyBallHotbedBiome : ModBiome
{
	public override int Music => YggdrasilContent.QuickMusic(ModAsset.JellyBallHotbed_BGM_Path);

	public override SceneEffectPriority Priority => SceneEffectPriority.Environment;

	public override string BestiaryIcon => ModAsset.JellyBallHotbedIcon_Mod;

	public override string BackgroundPath => ModAsset.YggdrasilTown_MapBackground_Mod;

	public override string MapBackground => ModAsset.YggdrasilTown_MapBackground_Mod;

	public override ModWaterStyle WaterStyle => ModContent.GetInstance<Water.YggdrasilTownWaterStyle>();

	public override Color? BackgroundColor => base.BackgroundColor;

	public override void Load()
	{
		base.Load();
	}

	public override bool IsBiomeActive(Player player)
	{
		return ModContent.GetInstance<YggdrasilBiomeTileCounter>().JellyBallSecretionCount > 150;
	}

	public override void OnInBiome(Player player)
	{
		if (Main.rand.NextBool(10))
		{
			Dust d = Dust.NewDustDirect(Main.screenPosition, Main.screenWidth, Main.screenHeight, ModContent.DustType<TinyJellyball>());
			if (Collision.IsWorldPointSolid(d.position))
			{
				d.active = false;
			}
			d.alpha = 255;
			d.scale = Main.rand.NextFloat(1.5f, 3f);
		}
		base.OnInBiome(player);
	}
}
