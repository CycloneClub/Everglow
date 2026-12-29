namespace Everglow.Yggdrasil.YggdrasilTown.Buffs;

public class SpritialDamage : ModBuff
{
	public override void SetStaticDefaults()
	{
		Main.debuff[Type] = true;
		Main.buffNoSave[Type] = true;
	}
}
