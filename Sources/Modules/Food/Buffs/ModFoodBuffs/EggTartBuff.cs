namespace Everglow.Food.Buffs.ModFoodBuffs;

public class EggTartBuff : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetModPlayer<FoodBuffModPlayer>().BonusCritDamage += 0.05f;
	}
}
