using Everglow.Commons.Templates;
using Everglow.Myth.TheFirefly.NPCs;
using Everglow.Myth.TheFirefly.Tiles;

namespace Everglow.Myth.TheFirefly.Items.Banners;

public class CentipedeHeadBanner : BannerItemBase<TheFireflyBannerTile>
{
	public override int BannerTileStyle => 0;

	public override int BannerNPCType => ModContent.NPCType<CentipedeHead>();
}
