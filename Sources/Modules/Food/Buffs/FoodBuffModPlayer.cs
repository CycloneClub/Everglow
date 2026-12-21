using Everglow.Commons.Utilities;
using Terraria.DataStructures;
using Terraria.Audio;
using Terraria.Localization;
using Everglow.Food.Buffs.VanillaFoodBuffs;

namespace Everglow.Food.Buffs;

public class FoodBuffModPlayer : ModPlayer
{
	public bool BananaBuff;
	public bool BananaDaiquiriBuff;
	public bool BananaSplitBuff;
	public bool DragonfruitBuff;
	public bool SmoothieofDarknessBuff;
	public bool EscargotBuff;
	public bool StarfruitBuff;
	public bool NachosBuff;
	public bool RoastedBirdBuff;
	public bool RoastedDuckBuff;
	public bool BloodyMoscatoBuff;
	public int BloodyMoscatoHealCount;
	public bool FriedEggBuff;
	public bool CherryBuff;
	public bool PiercoldWindBuff;
	public bool PurpleHooterBuff;
	public bool QuinceMarryBuff;
	public bool RedWineBuff;
	public bool SunriseBuff;
	public bool TricolourBuff;
	public bool BlueHawaiiBuff;
	public bool DreamYearningBuff;
	public bool KiwiJuiceBuff;
	public bool KiwiFruitBuff;
	public bool KiwiIceCreamBuff;
	public bool DurianBuff;
	public bool StinkyTofuBuff;
	public bool StrawberryBuff;
	public bool StrawberryIcecreamBuff;
	public bool CaramelPuddingBuff;
	public bool CantaloupeJellyBuff;
	public bool GreenStormBuff;

	internal float BonusCritDamage;

	public override void UpdateDead()
	{
		ResetFoodEffects();
		BloodyMoscatoHealCount = 0;
	}

	public override void ResetEffects()
	{
		ResetFoodEffects();
		BloodyMoscatoHealCount = Math.Max(BloodyMoscatoHealCount - 1, 0);
	}

	private void ResetFoodEffects()
	{
		BananaBuff = false;
		BananaDaiquiriBuff = false;
		BananaSplitBuff = false;
		DragonfruitBuff = false;
		SmoothieofDarknessBuff = false;
		EscargotBuff = false;
		StarfruitBuff = false;
		NachosBuff = false;
		RoastedBirdBuff = false;
		RoastedDuckBuff = false;
		BloodyMoscatoBuff = false;
		FriedEggBuff = false;
		CherryBuff = false;
		PiercoldWindBuff = false;
		PurpleHooterBuff = false;
		QuinceMarryBuff = false;
		RedWineBuff = false;
		SunriseBuff = false;
		TricolourBuff = false;
		BlueHawaiiBuff = false;
		DreamYearningBuff = false;
		KiwiJuiceBuff = false;
		KiwiFruitBuff = false;
		KiwiIceCreamBuff = false;
		DurianBuff = false;
		StinkyTofuBuff = false;
		StrawberryBuff = false;
		StrawberryIcecreamBuff = false;
		CaramelPuddingBuff = false;
		CantaloupeJellyBuff = false;
		GreenStormBuff = false;
		BonusCritDamage = 0f;
	}

	public override void PostUpdateEquips()
	{
		// Native equipment has established wingTimeMax. Combine food percentages once.
		float flightTime = 1f;
		if (RoastedBirdBuff)
		{
			flightTime += 0.25f;
		}
		if (RoastedDuckBuff)
		{
			flightTime += 0.1f;
		}
		if (EscargotBuff)
		{
			flightTime -= 0.9f;
		}
		Player.wingTimeMax = (int)(Player.wingTimeMax * flightTime);
	}

	public override void PostUpdateRunSpeeds()
	{
		if (EscargotBuff && !Player.mount.Active)
		{
			// -75% final jump speed, after native balloon and accessory bonuses.
			Player.jumpSpeed *= 1f - 0.75f;
		}
	}

	public override void PostUpdateBuffs()
	{
		if (StinkyTofuBuff)
		{
			foreach (NPC target in Main.npc)
			{
				if (!target.friendly && Main.rand.NextBool(100) && Player.WithinRange(target.Center, 300))
				{
					target.AddBuff(BuffID.Confused, 600);
				}
			}
		}

		var mp = Player.GetModPlayer<EverglowPlayer>();
		if (BananaBuff)
		{
			mp.ammoCost *= 1 - 0.05f;
		}
		if (BananaDaiquiriBuff)
		{
			mp.ammoCost *= 0;
		}
		if (BananaSplitBuff)
		{
			mp.ammoCost *= 1 - 0.05f;
		}
	}

	public override void ModifyHitNPC(NPC target, ref NPC.HitModifiers modifiers)
	{
		modifiers.CritDamage += BonusCritDamage;

		// An event enemy can also be a boss servant. Apply the special multiplier only once.
		if ((PurpleHooterBuff && Main.bloodMoon && NPCUtils.VanillaBloodMoonNPCs.Contains(target.type))
			|| (RedWineBuff && Main.snowMoon && NPCUtils.VanillaFrostMoonNPCs.Contains(target.type))
			|| (QuinceMarryBuff && Main.pumpkinMoon && NPCUtils.VanillaPumpkinMoonNPCs.Contains(target.type))
			|| (SunriseBuff && Main.eclipse && NPCUtils.VanillaEclipseNPCs.Contains(target.type))
			|| (TricolourBuff && target.GetGlobalNPC<FoodBuffGlobalNPC>().IsBossServant))
		{
			modifiers.FinalDamage *= 5f;
		}

		if (StrawberryBuff || StrawberryIcecreamBuff)
		{
			float distance = Math.Max(1f, Player.Distance(target.Center));
			if (StrawberryBuff)
			{
				modifiers.FinalDamage += Math.Clamp(MathF.Log10(10f + 1000f / distance) - 1f, 0f, 0.25f);
			}
			if (StrawberryIcecreamBuff)
			{
				modifiers.FinalDamage += Math.Clamp(MathF.Log(2.5f + 100f / distance) - 1f, 0f, 0.33f);
			}
		}
	}

	public override bool FreeDodge(Player.HurtInfo info)
	{
		// 50% chance to cancel a dodgeable hit and apply native dodge immunity.
		if (SmoothieofDarknessBuff && Main.rand.NextBool(2))
		{
			Player.NinjaDodge();
			return true;
		}
		return false;
	}

	public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
	{
		if (DragonfruitBuff)
		{
			target.AddBuff(BuffID.Oiled, 600);
			target.AddBuff(BuffID.OnFire, 600);
		}
		if (BloodyMoscatoBuff && BloodyMoscatoHealCount <= (Main.hardMode ? 150 : 75))
		{
			Player.HealEffect(2, true);
			Player.statLife += 2;
			BloodyMoscatoHealCount += 2;
		}
	}

	public override void Kill(double damage, int hitDirection, bool pvp, PlayerDeathReason damageSource)
	{
		if (CherryBuff)
		{
			SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode);
			// ScreenShaker Gsplayer = Player.GetModPlayer<ScreenShaker>();
			// Gsplayer.FlyCamPosition = new Vector2(0, 150).RotatedByRandom(6.283);
			ShakerManager.AddShaker(UndirectedShakerInfo.Create(Player.Center, 150));

			float k1 = Math.Clamp(Player.velocity.Length(), 1, 3);
			float k2 = Math.Clamp(Player.velocity.Length(), 6, 10);
			float k0 = 1f / 4 * k2;

			foreach (NPC target in Main.npc)
			{
				float Dis = (target.Center - Player.Center).Length();

				if (Dis < 250)
				{
					if (!target.dontTakeDamage && !target.friendly && target.active)
					{
						target.AddBuff(ModContent.BuffType<CherryBuff>(), 1800);
						Player.ApplyDamageToNPC(target, Math.Max(Player.HeldItem.damage * 4, 120), Math.Max(Player.HeldItem.knockBack * 4, 24), 0, Main.rand.NextBool(22, 33));
					}
				}
			}
			CombatText.NewText(Player.Hitbox, Color.HotPink, Language.GetTextValue("Mods.Everglow.Common.FoodSystem.Khan"));
			Player.ClearBuff(ModContent.BuffType<CherryBuff>());
		}
	}
}
