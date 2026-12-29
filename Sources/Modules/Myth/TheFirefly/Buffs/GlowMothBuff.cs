namespace Everglow.Myth.TheFirefly.Buffs;

public class GlowMothBuff : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[Type] = true;
		Main.buffNoTimeDisplay[Type] = true;
	}
}
