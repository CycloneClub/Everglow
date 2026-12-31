namespace Everglow.Commons.Compatibility;

public abstract class FargowiltasIntegration : ModSystem
{
	public sealed override void PostSetupContent()
	{
		if (ModLoader.TryGetMod("Fargowiltas", out var mutant))
		{
			Register(mutant);
		}
	}

	protected abstract void Register(Mod mutant);

	protected static void AddSummon<T>(Mod mutant, float progression, Func<bool> downed, int gold)
		where T : ModItem
	{
		mutant.Call("AddSummon", progression, ModContent.ItemType<T>(), downed, Item.buyPrice(gold: gold));
	}
}
