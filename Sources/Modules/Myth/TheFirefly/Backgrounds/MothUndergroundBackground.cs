namespace Everglow.Myth.TheFirefly.Backgrounds;

public class MothUndergroundBackground : ModUndergroundBackgroundStyle
{
	public override void FillTextureArray(int[] textureSlots)
	{
		textureSlots[0] = BackgroundTextureLoader.GetBackgroundSlot(Mod, ModAsset.FireflyUnderground0_Path);
		textureSlots[1] = BackgroundTextureLoader.GetBackgroundSlot(Mod, ModAsset.FireflyUnderground1_Path);
		textureSlots[2] = BackgroundTextureLoader.GetBackgroundSlot(Mod, ModAsset.FireflyUnderground2_Path);
		textureSlots[3] = BackgroundTextureLoader.GetBackgroundSlot(Mod, ModAsset.FireflyUnderground1_Path);
	}
}
