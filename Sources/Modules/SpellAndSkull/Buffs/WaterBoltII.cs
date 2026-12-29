namespace Everglow.SpellAndSkull.Buffs;

public class WaterBoltII : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.buffNoSave[Type] = true; // This buff won't save when you exit the world
	}
}
