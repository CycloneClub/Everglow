namespace Everglow.Myth.TheTusk.Buffs;

public class TuskStaff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}
}
