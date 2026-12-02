namespace Everglow.Yggdrasil.KelpCurtain.Buffs;

public class RedAlgaeMinionGyroscopeBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}
}
