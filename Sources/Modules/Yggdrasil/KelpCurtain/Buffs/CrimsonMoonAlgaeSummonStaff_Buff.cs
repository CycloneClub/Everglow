namespace Everglow.Yggdrasil.KelpCurtain.Buffs;

public class CrimsonMoonAlgaeSummonStaff_Buff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}
}
