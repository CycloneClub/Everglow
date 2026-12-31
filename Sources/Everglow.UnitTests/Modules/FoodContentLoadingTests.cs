using System.Reflection;
using System.Runtime.CompilerServices;
using Everglow.Food;
using Everglow.Food.FoodUtilities;
using Everglow.Food.Items;
using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Everglow.UnitTests.Modules;

[TestClass]
[DoNotParallelize]
public class FoodContentLoadingTests
{
	[TestInitialize]
	public void Initialize() => Program.SavePath = string.Empty;

	[TestMethod]
	[DataRow(false, false, false)]
	[DataRow(false, false, true)]
	[DataRow(false, true, false)]
	[DataRow(false, true, true)]
	[DataRow(true, false, false)]
	[DataRow(true, false, true)]
	[DataRow(true, true, false)]
	[DataRow(true, true, true)]
	public void TooltipsUseTheRegisteredBuffDescription(bool drink, bool customItem, bool replaceTooltip)
	{
		var cacheField = typeof(Lang).GetField("_buffDescriptionCache", BindingFlags.Static | BindingFlags.NonPublic)!;
		var descriptions = (LocalizedText[])cacheField.GetValue(null)!;
		var previousDescription = descriptions[BuffID.Regeneration];
		var previousFood = FoodGlobalItem.VanillaFoodInfos;
		var previousDrink = DrinkGlobalItem.VanillaDrinkInfos;
		try
		{
			const string expected = "+40 mana";
			descriptions[BuffID.Regeneration] = (LocalizedText)Activator.CreateInstance(
				typeof(LocalizedText), BindingFlags.Instance | BindingFlags.NonPublic,
				null, ["Mods.Everglow.Buffs.CookedFishBuff.Description", expected], null)!;
			var mod = (TooltipTestMod)RuntimeHelpers.GetUninitializedObject(typeof(TooltipTestMod));
			GlobalItem global = drink ? new DrinkGlobalItem() : new FoodGlobalItem();
			typeof(ModType).GetProperty(nameof(ModType.Mod))!.SetValue(global, mod);
			var item = new Item { type = drink ? ItemID.AppleJuice : ItemID.Apple };
			item.SetNameOverride("Test food");
			var food = new TooltipFood();
			var beverage = new TooltipDrink();
			FoodGlobalItem.VanillaFoodInfos = new Dictionary<int, FoodInfo>();
			DrinkGlobalItem.VanillaDrinkInfos = new Dictionary<int, DrinkInfo>();
			if (customItem)
			{
				typeof(Item).GetProperty(nameof(Item.ModItem))!.SetValue(item, drink ? beverage : food);
			}
			else if (drink)
			{
				DrinkGlobalItem.VanillaDrinkInfos[item.type] = beverage.DrinkInfo;
			}
			else
			{
				FoodGlobalItem.VanillaFoodInfos[item.type] = food.FoodInfo;
			}
			var title = new TooltipLine(mod, "ItemName", "Test food");
			var lines = new List<TooltipLine> { title };
			if (replaceTooltip)
			{
				lines.Add(new TooltipLine(mod, "Tooltip0", "Old tooltip"));
			}
			global.ModifyTooltips(item, lines);
			Assert.AreEqual(1, lines.Count(line => line.Text == expected), "Use the registered Buff description instead of reconstructing a legacy key from Name.");
			Assert.IsFalse(lines.Any(line => line.Text == "Old tooltip" || line.Text.Contains("BuffDescription.")));
			Assert.AreSame(title, lines[0]);
		}
		finally
		{
			descriptions[BuffID.Regeneration] = previousDescription;
			FoodGlobalItem.VanillaFoodInfos = previousFood;
			DrinkGlobalItem.VanillaDrinkInfos = previousDrink;
		}
	}

	private sealed class TooltipTestMod : Mod
	{
		public override string Name => "Everglow";
	}

	private sealed class TooltipFood : FoodBase
	{
		public override FoodInfo FoodInfo => new()
		{
			BuffType = BuffID.Regeneration,
			BuffTime = new FoodDuration(60),
			Satiety = 5,
			Name = "LegacyFoodName",
		};
	}

	private sealed class TooltipDrink : DrinkBase
	{
		public override DrinkInfo DrinkInfo => new()
		{
			BuffType = BuffID.Regeneration,
			BuffTime = new FoodDuration(60),
			Name = "LegacyDrinkName",
		};
	}
}
