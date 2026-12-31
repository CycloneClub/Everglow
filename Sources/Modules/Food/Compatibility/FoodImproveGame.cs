using Everglow.Food.Items;

namespace Everglow.Food.Compatibility;

public sealed class FoodImproveGame : ModSystem
{
	public override void PostSetupContent()
	{
		if (ModLoader.TryGetMod("ImproveGame", out var improveGame))
		{
			var drinks = Mod.GetContent<ModItem>().OfType<DrinkBase>()
				.Where(drink => drink.DrinkInfo.IsShortDuration)
				.Select(drink => drink.Type)
				.ToList();
			if (drinks.Count > 0)
			{
				improveGame.Call("IgnoreInfItem", drinks);
			}
		}
	}
}
