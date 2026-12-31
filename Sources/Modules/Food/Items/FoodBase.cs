namespace Everglow.Food.Items;

/// <summary>
/// 食物类物品的基类，填写FoodInfo即可
/// </summary>
public abstract class FoodBase : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Food;

	public abstract FoodInfo FoodInfo
	{
		get;
	}

	public override void SetDefaults()
	{
		var info = FoodInfo;
		Item.DefaultToFood(22, 22, info.BuffType, info.BuffTime.TotalFrames);
		Item.value = Item.buyPrice(0, 3);
		Item.rare = ItemRarityID.Blue;
	}
}

/// <summary>
/// 饮料类物品的基类，填写DrinkInfo即可
/// </summary>
public abstract class DrinkBase : ModItem
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Food;

	public abstract DrinkInfo DrinkInfo
	{
		get;
	}

	protected virtual bool UseGulpSound => true;

	public override void SetDefaults()
	{
		var info = DrinkInfo;
		Item.DefaultToFood(22, 22, info.BuffType, info.BuffTime.TotalFrames, useGulpSound: UseGulpSound);
		Item.value = Item.buyPrice(0, 3);
		Item.rare = ItemRarityID.Blue;
	}
}
