namespace Everglow.Yggdrasil.YggdrasilTown.Buffs;

public class YggdrasilStoneGyroscopeBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}
}
