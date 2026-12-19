using Everglow.Commons.Mechanics.PlayerBonuses;

namespace Everglow.Yggdrasil.YggdrasilTown.Buffs;

public class AuburnSelfReinforcing : ModBuff
{
	public override void Update(Player player, ref int buffIndex)
	{
		player.GetModPlayer<StatBonusPlayer>().AuburnSelfReinforcing = true;
		player.maxMinions += 1;
	}
}
