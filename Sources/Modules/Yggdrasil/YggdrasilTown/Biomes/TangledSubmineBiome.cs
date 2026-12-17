using Everglow.Commons.Mechanics.CustomBackground;
using Everglow.Commons.Utilities;
using Everglow.Yggdrasil.WorldGeneration;
using Everglow.Yggdrasil.YggdrasilTown.Background;

namespace Everglow.Yggdrasil.YggdrasilTown.Biomes;

public class TangledSubmineBiome : ModBiome
{
	public override string LocalizationCategory => LocalizationUtils.Categories.Biomes;

	public override string BestiaryIcon => Commons.ModAsset.Cavern_Mod;

	public override string BackgroundPath => ModAsset.YggdrasilTown_MapBackground_Mod;

	public override Color? BackgroundColor => new Color(214, 223, 236);

	public override int Music => -1;

	public override bool IsBiomeActive(Player player) =>
		YggdrasilWorld.InYggdrasil && YggdrasilTownGeneration.IsInTangledSubmine(player.Center.ToTileCoordinates());

	public override void SpecialVisuals(Player player, bool isActive)
	{
		// 从镇内看向矿道时，视野内的洞口也要遮住远景。
		if (Main.dedServ || TangledSubmineBackground.GetVisibleMineBounds().IsEmpty)
		{
			return;
		}

		ModContent.GetInstance<BackgroundSystem>().AddBackgroundSlide(new TangledSubmineBackground());
	}
}
