using Everglow.Food.Buffs.ModDrinkBuffs;
using Everglow.Food.FoodUtilities;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;

namespace Everglow.Food.Items.ModDrink;

public class PiercoldWind : DrinkBase
{
	public override DrinkInfo DrinkInfo
	{
		get
		{
			return new DrinkInfo()
			{
				Thirsty = false,
				BuffType = ModContent.BuffType<PiercoldWindBuff>(),
				BuffTime = new FoodDuration(1, 0, 0),
				Name = "PiercoldWindBuff",
			};
		}
	}

	public override void SetStaticDefaults()
	{
		CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 5;

		Main.RegisterItemAnimation(Type, new DrawAnimationVertical(int.MaxValue, 3));

		ItemID.Sets.FoodParticleColors[Item.type] = new Color[3]
		{
			new Color(70, 45, 181),
			new Color(74, 173, 226),
			new Color(53, 86, 161),
		};

		ItemID.Sets.IsFood[Type] = true;
	}
}
