using Everglow.Commons.Templates;
using Everglow.Myth.TheFirefly.NPCs;
using Everglow.Myth.TheFirefly.Tiles;

namespace Everglow.Myth.TheFirefly.Items.Banners;

public class Dendroid_NormalBanner : BannerItemBase<TheFireflyBannerTile>
{
	public override int BannerTileStyle => 1;

	public override int BannerNPCType => ModContent.NPCType<Dendroid_Normal>();
}
