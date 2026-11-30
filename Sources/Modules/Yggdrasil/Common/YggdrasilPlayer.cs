using Everglow.Commons.Mechanics;
using Everglow.Yggdrasil.KelpCurtain.Buffs;
using Everglow.Yggdrasil.KelpCurtain.Cooldowns;
using Everglow.Yggdrasil.KelpCurtain.Items.Armors.DevilHeart;
using Everglow.Yggdrasil.KelpCurtain.Items.Armors.Molluscs;
using Everglow.Yggdrasil.KelpCurtain.Items.PermanentBoosters;
using Everglow.Yggdrasil.KelpCurtain.Items.Weapons.Ruin;
using Everglow.Yggdrasil.KelpCurtain.Projectiles.Summon;
using Everglow.Yggdrasil.Netcode;
using Everglow.Yggdrasil.YggdrasilTown.Buffs;
using Everglow.Yggdrasil.YggdrasilTown.Cooldowns;
using Everglow.Yggdrasil.YggdrasilTown.Items.Armors.Auburn;
using Everglow.Yggdrasil.YggdrasilTown.Items.PermanentBoosters;
using Everglow.Yggdrasil.YggdrasilTown.VFXs;
using SubworldLibrary;
using Terraria.GameInput;
using Terraria.ModLoader.IO;
using static Everglow.Yggdrasil.KelpCurtain.Items.Armors.Ruin.RuinMask;
using static Everglow.Yggdrasil.YggdrasilTown.Items.Accessories.IstafelsSunfireGrasp;

namespace Everglow.Yggdrasil.Common;

public class YggdrasilPlayer : ModPlayer
{
	// Vanilla bonuses are 80% reduced in Yggdrasil, while Yggdrasil bonuses are reduced in vanilla worlds.
	// Vanilla bonuses can provide +60 life(life crystal) and +36 mana(mana crystal) in Yggdrasil.
	// In YggdrasilTown, players can gain +160 life and +100 mana (Life 320, Mana 156).
	// In KelpCurtain, players can gain +50 life (Life 370, Mana 156).
	#region Permanent Boosters

	/// <summary>
	/// <see cref="AntiHeavenSicknessPill"/>
	/// Provide total 20 + 10 + 5 + 3 + 2 = 40 life bonus.
	/// YggdrasilTown
	/// </summary>
	public int ConsumedAntiHeavenSicknessPill { get; set; }

	/// <summary>
	/// <see cref="JadeFruit"/>"/>
	/// Provide 5 life bonus per fruit, max 10 fruits (50 life).
	/// KelpCurtain
	/// </summary>
	public int ConsumedJadeGlazeFruit { get; set; }

	/// <summary>
	/// <see cref="LampBorerHoney"/>
	/// Provide 1 life bonus per honey, max 40 uses (40 life).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedLampBorerHoney { get; set; }

	/// <summary>
	/// <see cref="SquamousCore"/>
	/// Provide 30 life bonus per core, max 1 cores (30 life).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedSquamousCore { get; set; }

	/// <summary>
	/// <see cref="MagicOrganExtract"/>
	/// Provide 5 mana bonus per extract, max 6 extracts (30 mana).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedMagicOrganExtract { get; set; }

	/// <summary>
	/// <see cref="ActivatedManaSpringPowder"/>
	/// Provide 5 mana bonus per powder, max 4 powders (20 mana).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedActivatedManaSpringPowder { get; set; }

	/// <summary>
	/// Permanent health and mana gained by staying submerged in Jelly Ball nutrition liquid.
	/// </summary>
	public const int MaxJellyBallNutritionBonuses = 10;

	/// <summary>
	/// Provide 5 life and 5 mana bonus, max 10 times(50 life, 50 mana).
	/// </summary>
	public int ConsumedJellyBallNutrition { get; set; }

	public int JellyBallNutritionTimer;

	public bool UseAntiHeavenSicknessPill()
	{
		if (ConsumedAntiHeavenSicknessPill < AntiHeavenSicknessPill.AntiHeavenSicknessPillMax)
		{
			ConsumedAntiHeavenSicknessPill++;
			return true;
		}
		return false;
	}

	public bool UseJadeGlazeFruit()
	{
		if (ConsumedJadeGlazeFruit < JadeFruit.MaxJadeFruits)
		{
			ConsumedJadeGlazeFruit++;
			return true;
		}
		return false;
	}

	public bool UseSquamousCore()
	{
		if (ConsumedSquamousCore < SquamousCore.SquamousCoreMax)
		{
			ConsumedSquamousCore++;
			return true;
		}
		return false;
	}

	public bool UseLampBorerHoney()
	{
		if (ConsumedLampBorerHoney < LampBorerHoney.MaxUse)
		{
			ConsumedLampBorerHoney++;
			return true;
		}
		return false;
	}

	public bool UseMagicOrganExtract()
	{
		if (ConsumedMagicOrganExtract < MagicOrganExtract.MaxUse)
		{
			ConsumedMagicOrganExtract++;
			return true;
		}
		return false;
	}

	public bool UseActivatedManaSpringPowder()
	{
		if (ConsumedActivatedManaSpringPowder < ActivatedManaSpringPowder.MaxUse)
		{
			ConsumedActivatedManaSpringPowder++;
			return true;
		}
		return false;
	}

	#endregion

	#region Armors

	public bool lightSeekerRangedSet = false;
	public bool devilHeartSet = false;
	public bool molluscsSet = false;
	public bool auburnSet = false;
	public bool ruinSet = false;

	#endregion

	#region Accessories

	public bool istafelsSunfireGrasp = false;

	#endregion

	public override bool CloneNewInstances => true;

	public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
	{
		base.ModifyMaxStats(out health, out mana);

		bool inYggdrasil = YggdrasilWorld.InYggdrasil;
		bool inVanillaWorld = !SubworldSystem.AnyActive();
		float yggdrasilBonusMultiplier = inYggdrasil ? 1f : inVanillaWorld ? 0.2f : 1f;
		health.Base += (AntiHeavenSicknessPill.LifeBonusTable.Take(ConsumedAntiHeavenSicknessPill).Sum(p => p.Value)
			+ (ConsumedJadeGlazeFruit * JadeFruit.LifePerJadeFruit)
			+ (ConsumedSquamousCore * SquamousCore.SquamousCoreLife)
			+ (ConsumedLampBorerHoney * LampBorerHoney.LifePerHoney)
			+ (ConsumedJellyBallNutrition * 5)) * yggdrasilBonusMultiplier;

		mana.Base += (ConsumedMagicOrganExtract * MagicOrganExtract.ManaPerUse
			+ ConsumedActivatedManaSpringPowder * ActivatedManaSpringPowder.ManaPerUse
			+ ConsumedJellyBallNutrition * 5) * yggdrasilBonusMultiplier;

		if (inYggdrasil)
		{
			health.Base -= Player.ConsumedLifeCrystals * 16;
			health.Base -= Player.ConsumedLifeFruit * 4;
			mana.Base -= Player.ConsumedManaCrystals * 16;
		}
	}

	public void UpdateInJellyBallNutritionLiquid()
	{
		if (ConsumedJellyBallNutrition >= MaxJellyBallNutritionBonuses)
		{
			JellyBallNutritionTimer = 0;
			return;
		}

		if (JellyBallNutritionTimer == 0)
		{
			JellyBallNutritionChargeRing jRing = new JellyBallNutritionChargeRing();
			jRing.Owner = Player;
			jRing.Active = true;
			jRing.Visible = true;
			jRing.Timer = 0;
			Ins.VFXManager.Add(jRing);
		}
		JellyBallNutritionTimer++;
		if (JellyBallNutritionTimer < 10 * 60)
		{
			return;
		}

		JellyBallNutritionTimer = 0;
		ConsumedJellyBallNutrition++;
		Player.HealLife(5, true);
		Player.HealMana(5, true);
		if (Main.netMode == NetmodeID.Server)
		{
			SyncPlayer(toWho: -1, fromWho: -1, newPlayer: false);
		}
	}

	public override void ResetEffects()
	{
		lightSeekerRangedSet = false;
		devilHeartSet = false;
		molluscsSet = false;
		auburnSet = false;
		ruinSet = false;

		istafelsSunfireGrasp = false;
	}

	public override void ProcessTriggers(TriggersSet triggersSet)
	{
		if (EverglowKeyBinds.ArmorSetBonusHotKey.JustPressed)
		{
			if (devilHeartSet && !Player.HasCooldown<DevilHeartSetCooldown>())
			{
				Player.AddBuff(ModContent.BuffType<DevilHeartSetBuff>(), DevilHeartLightBreastPlate.BuffDuration);
				Player.AddCooldown(DevilHeartSetCooldown.ID, DevilHeartLightBreastPlate.CooldownDuration);
			}

			if (auburnSet && !Player.HasCooldown<AuburnSelfReinforcingCooldown>())
			{
				Player.AddBuff(ModContent.BuffType<AuburnSelfReinforcing>(), AuburnHoodie.BuffDuration);
				Player.AddCooldown(AuburnSelfReinforcingCooldown.ID, AuburnHoodie.BuffCooldown);
			}

			if (ruinSet
				&& Player.HeldItem.type == ModContent.ItemType<WoodlandWraithStaff>()
				&& !Player.HasCooldown<RuinSetCooldown>())
			{
				Player.AddBuff(ModContent.BuffType<RuinSetBuff>(), RuinSetPlayer.BuffDuration);
				Player.AddCooldown(RuinSetCooldown.ID, RuinSetPlayer.CooldownDuration);
				Projectile.NewProjectile(Player.GetSource_FromAI(), Player.Center, Player.velocity, ModContent.ProjectileType<WoodlandWraithStaff_SetAnimation>(), 0, 0, Player.whoAmI);
			}

			if (molluscsSet && !Player.HasCooldown<MolluscsSetCooldown>())
			{
				Player.AddBuff(ModContent.BuffType<MolluscsSetBuff>(), ShellMolluscsBreastPlate.BuffDuration);
				Player.AddCooldown(MolluscsSetCooldown.ID, ShellMolluscsBreastPlate.CooldownDuration);
			}
		}

		if (EverglowKeyBinds.AccessorySkillKey.JustPressed)
		{
			if (istafelsSunfireGrasp && !Player.HasCooldown<IstafelsSunfireGraspSkillCooldown>())
			{
				Player.GetModPlayer<IstafelsSunfireGraspPlayer>().SkillEnable = true;
			}
		}
	}

	public override bool CanUseItem(Item item)
	{
		if (item.type == ModContent.ItemType<AntiHeavenSicknessPill>())
		{
			return ConsumedAntiHeavenSicknessPill < AntiHeavenSicknessPill.AntiHeavenSicknessPillMax;
		}
		else if (item.type == ModContent.ItemType<JadeFruit>())
		{
			return ConsumedJadeGlazeFruit < JadeFruit.MaxJadeFruits;
		}
		else if (item.type == ModContent.ItemType<LampBorerHoney>())
		{
			return ConsumedLampBorerHoney < LampBorerHoney.MaxUse;
		}
		else if (item.type == ModContent.ItemType<SquamousCore>())
		{
			return ConsumedSquamousCore < SquamousCore.SquamousCoreMax;
		}

		return base.CanUseItem(item);
	}

	public override void SaveData(TagCompound tag)
	{
		tag[nameof(ConsumedAntiHeavenSicknessPill)] = ConsumedAntiHeavenSicknessPill;
		tag[nameof(ConsumedJadeGlazeFruit)] = ConsumedJadeGlazeFruit;
		tag[nameof(ConsumedSquamousCore)] = ConsumedSquamousCore;
		tag[nameof(ConsumedLampBorerHoney)] = ConsumedLampBorerHoney;
		tag[nameof(ConsumedMagicOrganExtract)] = ConsumedMagicOrganExtract;
		tag[nameof(ConsumedActivatedManaSpringPowder)] = ConsumedActivatedManaSpringPowder;
		tag[nameof(ConsumedJellyBallNutrition)] = ConsumedJellyBallNutrition;
	}

	public override void LoadData(TagCompound tag)
	{
		ConsumedMagicOrganExtract = Math.Clamp(tag.GetInt(nameof(ConsumedMagicOrganExtract)), 0, MagicOrganExtract.MaxUse);
		ConsumedActivatedManaSpringPowder = Math.Clamp(tag.GetInt(nameof(ConsumedActivatedManaSpringPowder)), 0, ActivatedManaSpringPowder.MaxUse);
		ConsumedJellyBallNutrition = Math.Clamp(tag.GetInt(nameof(ConsumedJellyBallNutrition)), 0, MaxJellyBallNutritionBonuses);
		JellyBallNutritionTimer = 0;
		if (tag.TryGet(nameof(ConsumedAntiHeavenSicknessPill), out int life1))
		{
			ConsumedAntiHeavenSicknessPill = life1;
		}
		if (tag.TryGet(nameof(ConsumedJadeGlazeFruit), out int life2))
		{
			ConsumedJadeGlazeFruit = life2;
		}
		if (tag.TryGet(nameof(ConsumedSquamousCore), out int mana1))
		{
			ConsumedSquamousCore = mana1;
		}
		if (tag.TryGet(nameof(ConsumedLampBorerHoney), out int honey))
		{
			ConsumedLampBorerHoney = honey;
		}
	}

	public override void SyncPlayer(int toWho, int fromWho, bool newPlayer)
	{
		ModIns.PacketResolver.Send(
			new PermanentBoostPacket()
			{
				playerId = Player.whoAmI,
				consumedAntiHeavenSicknessPill = ConsumedAntiHeavenSicknessPill,
				consumedJadeGlazeFruit = ConsumedJadeGlazeFruit,
				consumedSquamousCore = ConsumedSquamousCore,
				consumedLampBorerHoney = ConsumedLampBorerHoney,
				consumedMagicOrganExtract = ConsumedMagicOrganExtract,
				consumedActivatedManaSpringPowder = ConsumedActivatedManaSpringPowder,
				consumedJellyBallNutrition = ConsumedJellyBallNutrition,
			}, toWho, fromWho);
	}

	public override void CopyClientState(ModPlayer targetCopy)
	{
		var clone = (YggdrasilPlayer)targetCopy;
		clone.ConsumedLampBorerHoney = ConsumedLampBorerHoney;
		clone.ConsumedAntiHeavenSicknessPill = ConsumedAntiHeavenSicknessPill;
		clone.ConsumedJadeGlazeFruit = ConsumedJadeGlazeFruit;
		clone.ConsumedSquamousCore = ConsumedSquamousCore;
		clone.ConsumedMagicOrganExtract = ConsumedMagicOrganExtract;
		clone.ConsumedActivatedManaSpringPowder = ConsumedActivatedManaSpringPowder;
		clone.ConsumedJellyBallNutrition = ConsumedJellyBallNutrition;
	}

	public override void SendClientChanges(ModPlayer clientPlayer)
	{
		var clone = (YggdrasilPlayer)clientPlayer;
		if (ConsumedLampBorerHoney != clone.ConsumedLampBorerHoney
			|| ConsumedMagicOrganExtract != clone.ConsumedMagicOrganExtract
			|| ConsumedActivatedManaSpringPowder != clone.ConsumedActivatedManaSpringPowder
			|| ConsumedJellyBallNutrition != clone.ConsumedJellyBallNutrition)
		{
			SyncPlayer(toWho: -1, fromWho: Main.myPlayer, newPlayer: false);
		}
	}

	public void ModifyTouchDangrousTile()
	{
	}

	public override void ModifyHurt(ref Player.HurtModifiers modifiers)
	{
		Collision.HurtTile hurtTile = Player.GetHurtTile();
		if (hurtTile.type == ModContent.TileType<KelpCurtain.Tiles.DeathJadeLake.JadeLakeBloodVineAlgea>() && Player.HasBuff(ModContent.BuffType<RedAlgaeDebuff>()))
		{
			modifiers.FinalDamage.Additive += 1.5f;
		}
		base.ModifyHurt(ref modifiers);
	}
}
