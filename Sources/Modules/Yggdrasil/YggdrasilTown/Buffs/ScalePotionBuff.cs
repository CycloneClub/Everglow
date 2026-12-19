namespace Everglow.Yggdrasil.YggdrasilTown.Buffs;

public class ScalePotionBuff : ModBuff
{
	public override string LocalizationCategory => LocalizationUtils.Categories.Buffs;

	public override void Update(Player player, ref int buffIndex)
	{
		player.GetModPlayer<ScalePotionPlayer>().ScalePotionActive = true;
	}

	public class ScalePotionPlayer : ModPlayer
	{
		public bool ScalePotionActive { get; set; }

		public override void ResetEffects()
		{
			ScalePotionActive = false;
		}

		public override void ModifyHitByNPC(NPC npc, ref Player.HurtModifiers modifiers)
		{
			if (ScalePotionActive)
			{
				modifiers.FinalDamage *= 0.95f;
			}
		}
	}
}
