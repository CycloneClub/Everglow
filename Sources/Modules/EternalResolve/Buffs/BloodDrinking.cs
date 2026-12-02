namespace Everglow.EternalResolve.Buffs;

public class BloodDrinking : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}
}
