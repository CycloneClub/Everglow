using Everglow.Commons.Mechanics;
using Everglow.Yggdrasil.KelpCurtain.Buffs;
using Everglow.Yggdrasil.KelpCurtain.Cooldowns;
using Everglow.Yggdrasil.KelpCurtain.Items.Armors.DevilHeart;
using Everglow.Yggdrasil.KelpCurtain.Items.Armors.Molluscs;
using Everglow.Yggdrasil.KelpCurtain.Items.PermanentBoosters;
using Everglow.Yggdrasil.KelpCurtain.Items.Weapons.Ruin;
using Everglow.Yggdrasil.KelpCurtain.Projectiles.Summon;
using Everglow.Yggdrasil.Netcode;
using Everglow.Yggdrasil.YggdrasilTown.Biomes;
using Everglow.Yggdrasil.YggdrasilTown.Buffs;
using Everglow.Yggdrasil.YggdrasilTown.Cooldowns;
using Everglow.Yggdrasil.YggdrasilTown.Dusts;
using Everglow.Yggdrasil.YggdrasilTown.Items.Armors.Auburn;
using Everglow.Yggdrasil.YggdrasilTown.Items.PermanentBoosters;
using Everglow.Yggdrasil.YggdrasilTown.Liquids;
using Everglow.Yggdrasil.YggdrasilTown.VFXs;
using SubworldLibrary;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.ModLoader.IO;
using static Everglow.Yggdrasil.KelpCurtain.Items.Armors.Ruin.RuinMask;
using static Everglow.Yggdrasil.YggdrasilTown.Items.Accessories.IstafelsSunfireGrasp;
using static Everglow.Yggdrasil.YggdrasilTown.Items.Accessories.JellyBallDashBubble;

namespace Everglow.Yggdrasil.Common;

public class YggdrasilPlayer : ModPlayer
{
	// Vanilla bonuses are 80% reduced in Yggdrasil, while Yggdrasil bonuses are reduced in vanilla worlds.
	// Vanilla bonuses can provide +60 life(life crystal) and +36 mana(mana crystal) in Yggdrasil.
	// In YggdrasilTown, players can gain +160 life and +100 mana (Life 320, Mana 156).
	// In KelpCurtain, players can gain +50 life (Life 370, Mana 156).
	#region Permanent Boosters

	private int consumedAntiHeavenSicknessPill;

	/// <summary>
	/// <see cref="AntiHeavenSicknessPill"/>
	/// Provide total 20 + 10 + 5 + 3 + 2 = 40 life bonus.
	/// YggdrasilTown
	/// </summary>
	public int ConsumedAntiHeavenSicknessPill
	{
		get => consumedAntiHeavenSicknessPill;
		set => consumedAntiHeavenSicknessPill = Math.Clamp(value, 0, AntiHeavenSicknessPill.MaxUse);
	}

	private int consumedJadeGlazeFruit;

	/// <summary>
	/// <see cref="JadeFruit"/>"/>
	/// Provide 5 life bonus per fruit, max 10 fruits (50 life).
	/// KelpCurtain
	/// </summary>
	public int ConsumedJadeGlazeFruit
	{
		get => consumedJadeGlazeFruit;
		set => consumedJadeGlazeFruit = Math.Clamp(value, 0, JadeFruit.MaxUse);
	}

	private int consumedLampBorerHoney;

	/// <summary>
	/// <see cref="LampBorerHoney"/>
	/// Provide 1 life bonus per honey, max 40 uses (40 life).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedLampBorerHoney
	{
		get => consumedLampBorerHoney;
		set => consumedLampBorerHoney = Math.Clamp(value, 0, LampBorerHoney.MaxUse);
	}

	private int consumedSquamousCore;

	/// <summary>
	/// <see cref="SquamousCore"/>
	/// Provide 30 life bonus per core, max 1 cores (30 life).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedSquamousCore
	{
		get => consumedSquamousCore;
		set => consumedSquamousCore = Math.Clamp(value, 0, SquamousCore.MaxUse);
	}

	private int consumedMagicOrganExtract;

	/// <summary>
	/// <see cref="MagicOrganExtract"/>
	/// Provide 5 mana bonus per extract, max 6 extracts (30 mana).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedMagicOrganExtract
	{
		get => consumedMagicOrganExtract;
		set => consumedMagicOrganExtract = Math.Clamp(value, 0, MagicOrganExtract.MaxUse);
	}

	private int consumedActivatedManaSpringPowder;

	/// <summary>
	/// <see cref="ActivatedManaSpringPowder"/>
	/// Provide 5 mana bonus per powder, max 4 powders (20 mana).
	/// YggdrasilTown
	/// </summary>
	public int ConsumedActivatedManaSpringPowder
	{
		get => consumedActivatedManaSpringPowder;
		set => consumedActivatedManaSpringPowder = Math.Clamp(value, 0, ActivatedManaSpringPowder.MaxUse);
	}

	private int consumedJellyBallNutrition;

	/// <summary>
	/// Provide 5 life and 5 mana bonus, max 10 times(50 life, 50 mana).
	/// </summary>
	public int ConsumedJellyBallNutrition
	{
		get => consumedJellyBallNutrition;
		set => consumedJellyBallNutrition = Math.Clamp(value, 0, JellyBallNutritionLiquid.MaxUse);
	}

	private static int ScalePermanentBonus(int value) => SubworldSystem.AnyActive() ? value : (int)Math.Round(value / 5d);

	public bool UseAntiHeavenSicknessPill()
	{
		if (ConsumedAntiHeavenSicknessPill < AntiHeavenSicknessPill.MaxUse)
		{
			var bonuses = AntiHeavenSicknessPill.LifeBonusTable;
			int previousLife = bonuses.Values.Take(ConsumedAntiHeavenSicknessPill).Sum();
			ConsumedAntiHeavenSicknessPill++;
			int increase = ScalePermanentBonus(previousLife + bonuses[ConsumedAntiHeavenSicknessPill]) - ScalePermanentBonus(previousLife);
			if (increase > 0)
			{
				Player.UseHealthMaxIncreasingItem(increase);
			}
			return true;
		}
		return false;
	}

	public bool UseJadeGlazeFruit()
	{
		if (ConsumedJadeGlazeFruit < JadeFruit.MaxUse)
		{
			Player.UseHealthMaxIncreasingItem(ScalePermanentBonus(JadeFruit.LifePerJadeFruit));
			ConsumedJadeGlazeFruit++;
			return true;
		}
		return false;
	}

	public bool UseSquamousCore()
	{
		if (ConsumedSquamousCore < SquamousCore.MaxUse)
		{
			Player.UseHealthMaxIncreasingItem(ScalePermanentBonus(SquamousCore.SquamousCoreLife));
			ConsumedSquamousCore++;
			return true;
		}
		return false;
	}

	public bool UseLampBorerHoney()
	{
		if (ConsumedLampBorerHoney < LampBorerHoney.MaxUse)
		{
			int previousLife = ScalePermanentBonus(ConsumedLampBorerHoney * LampBorerHoney.LifePerHoney);
			ConsumedLampBorerHoney++;
			int increase = ScalePermanentBonus(ConsumedLampBorerHoney * LampBorerHoney.LifePerHoney) - previousLife;
			if (increase > 0)
			{
				Player.UseHealthMaxIncreasingItem(increase);
			}
			return true;
		}
		return false;
	}

	public bool UseMagicOrganExtract()
	{
		if (ConsumedMagicOrganExtract < MagicOrganExtract.MaxUse)
		{
			Player.UseManaMaxIncreasingItem(ScalePermanentBonus(MagicOrganExtract.ManaPerUse));
			ConsumedMagicOrganExtract++;
			return true;
		}
		return false;
	}

	public bool UseActivatedManaSpringPowder()
	{
		if (ConsumedActivatedManaSpringPowder < ActivatedManaSpringPowder.MaxUse)
		{
			Player.UseManaMaxIncreasingItem(ScalePermanentBonus(ActivatedManaSpringPowder.ManaPerUse));
			ConsumedActivatedManaSpringPowder++;
			return true;
		}
		return false;
	}

	public bool UseJellyBallNutrition()
	{
		if (ConsumedJellyBallNutrition < JellyBallNutritionLiquid.MaxUse)
		{
			Player.UseManaMaxIncreasingItem(ScalePermanentBonus(JellyBallNutritionLiquid.ManaPerUse));
			Player.UseHealthMaxIncreasingItem(ScalePermanentBonus(JellyBallNutritionLiquid.LifePerUse));
			ConsumedJellyBallNutrition++;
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

	public bool IstafelsSunfireGrasp_Equipped = false;
	public bool JellyBallDashBubble_Equipped = false;

	#endregion

	public bool InJellyBallNutrition = false;

	public int JellyBallNutritionTimer;

	public const int JellyBallNutritionTimerMax = 10 * 60;

	public override void PostUpdate()
	{
		if (!Main.dedServ && Player.whoAmI == Main.myPlayer && Player.active && !Player.dead)
		{
			if (YggdrasilWorld.InYggdrasil && Player.InModBiome<JellyBallHotbedBiome>() && InJellyBallNutrition)
			{
				if (ConsumedJellyBallNutrition >= JellyBallNutritionLiquid.MaxUse)
				{
					JellyBallNutritionTimer = 0;
					return;
				}

				if (JellyBallNutritionTimer == 0)
				{
					Ins.VFXManager.Add(new JellyBallNutritionChargeRing
					{
						Owner = Player,
						Active = true,
						Visible = true,
						Timer = 0,
					});
				}
				JellyBallNutritionTimer++;
				if (JellyBallNutritionTimer < JellyBallNutritionTimerMax)
				{
					return;
				}

				JellyBallNutritionTimer = 0;
				UseJellyBallNutrition();

				Dust dust = Dust.NewDustDirect(Player.position - new Vector2(5), Player.width, Player.height, ModContent.DustType<JellyballTorchDust>());
				dust.rotation = Main.rand.NextFloat(MathHelper.TwoPi);
				dust.frame = new Rectangle(Main.rand.Next(3) * 10, 0, 10, 10);
				dust.alpha = 0;
				dust.scale = Main.rand.NextFloat(0.95f, 2.25f);
			}
			else
			{
				JellyBallNutritionTimer = 0;
			}
		}
	}

	public override bool CloneNewInstances => true;

	public override void ModifyMaxStats(out StatModifier health, out StatModifier mana)
	{
		base.ModifyMaxStats(out health, out mana);

		health.Base += ScalePermanentBonus(AntiHeavenSicknessPill.LifeBonusTable.Values.Take(ConsumedAntiHeavenSicknessPill).Sum())
			+ ScalePermanentBonus(ConsumedJadeGlazeFruit * JadeFruit.LifePerJadeFruit)
			+ ScalePermanentBonus(ConsumedSquamousCore * SquamousCore.SquamousCoreLife)
			+ ScalePermanentBonus(ConsumedLampBorerHoney * LampBorerHoney.LifePerHoney)
			+ ScalePermanentBonus(ConsumedJellyBallNutrition * JellyBallNutritionLiquid.LifePerUse);
		mana.Base += ScalePermanentBonus(ConsumedMagicOrganExtract * MagicOrganExtract.ManaPerUse)
			+ ScalePermanentBonus(ConsumedActivatedManaSpringPowder * ActivatedManaSpringPowder.ManaPerUse)
			+ ScalePermanentBonus(ConsumedJellyBallNutrition * JellyBallNutritionLiquid.ManaPerUse);

		if (YggdrasilWorld.InYggdrasil)
		{
			health.Base -= Player.ConsumedLifeCrystals * 16;
			health.Base -= Player.ConsumedLifeFruit * 4;
			mana.Base -= Player.ConsumedManaCrystals * 16;
		}
	}

	public override void ResetEffects()
	{
		lightSeekerRangedSet = false;
		devilHeartSet = false;
		molluscsSet = false;
		auburnSet = false;
		ruinSet = false;

		IstafelsSunfireGrasp_Equipped = false;
		JellyBallDashBubble_Equipped = false;

		InJellyBallNutrition = false;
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
			if (IstafelsSunfireGrasp_Equipped && !Player.HasCooldown<IstafelsSunfireGraspSkillCooldown>())
			{
				Player.GetModPlayer<IstafelsSunfireGraspPlayer>().SkillEnable = true;
			}
		}
		if (EverglowKeyBinds.AccessoryDashKey.JustPressed)
		{
			if (JellyBallDashBubble_Equipped && !Player.HasCooldown<JellyBallDashBubble_Dash_Cooldown>())
			{
				Player.GetModPlayer<JellyBallDashBubblePlayer>().JellyBallDashBubbleEnable = true;
			}
		}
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
		ConsumedAntiHeavenSicknessPill = tag.GetInt(nameof(ConsumedAntiHeavenSicknessPill));
		ConsumedJadeGlazeFruit = tag.GetInt(nameof(ConsumedJadeGlazeFruit));
		ConsumedSquamousCore = tag.GetInt(nameof(ConsumedSquamousCore));
		ConsumedLampBorerHoney = tag.GetInt(nameof(ConsumedLampBorerHoney));
		ConsumedMagicOrganExtract = tag.GetInt(nameof(ConsumedMagicOrganExtract));
		ConsumedActivatedManaSpringPowder = tag.GetInt(nameof(ConsumedActivatedManaSpringPowder));
		ConsumedJellyBallNutrition = tag.GetInt(nameof(ConsumedJellyBallNutrition));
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

	public override void ModifyHurt(ref Player.HurtModifiers modifiers)
	{
		Collision.HurtTile hurtTile = Player.GetHurtTile();
		if (hurtTile.type == ModContent.TileType<KelpCurtain.Tiles.DeathJadeLake.JadeLakeBloodVineAlgea>() && Player.HasBuff(ModContent.BuffType<RedAlgaeDebuff>()))
		{
			modifiers.FinalDamage.Additive += 1.5f;
		}
	}
}
