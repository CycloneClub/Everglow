using Everglow.Yggdrasil.Common;
using Everglow.Yggdrasil.Common.UniqueEnemiesTemplates;
using Everglow.Yggdrasil.KelpCurtain.Dusts;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.KelpCurtain.NPCs;

/// <summary>
/// 叶飞棍（Verdant Rods），亡碧湖（Death Jade Lake）与森雨幽谷（Valley of Lush and Moist）的中立飞棍。
/// Design row: 叶飞棍, heading block id RPs8db7IMof8ilxWLPNccOtPnBe,
/// stats table EU6pdMiwLoZxqNxi0KDcnceonBb, behavior CFCDdFU78ozdhSxpAQsc64btnyd,
/// drop H2dQdrngYoGevPxYaDlc5oganOg (D-28 full implementation).
/// This file sits beside the already-approved VerdantRods.png (54x432, an eight-frame vertical
/// strip), so tML's default texture resolution finds the art with no Texture override, no
/// handwritten asset path and no asset move.
/// </summary>
public class VerdantRods : FlyingRod
{
	/// <summary>
	/// The design gives no suffocation cadence, so a conservative 30-tick interval with a small
	/// drain is used and recorded in 03-DEVIATIONS.md section 4 (D-34).
	/// </summary>
	private const int SuffocationInterval = 30;

	/// <summary>
	/// The per-tick suffocation drain. Deliberately small: the design says the rod suffocates in
	/// water like a vanilla land creature but can fly out, so the drain must never kill it.
	/// </summary>
	private const int SuffocationDamage = 2;

	/// <summary>
	/// Named wrapper over <c>NPC.localAI[0]</c>: the ticks elapsed while the rod is submerged.
	/// </summary>
	private int SuffocationTimer
	{
		get => (int)NPC.localAI[0];
		set => NPC.localAI[0] = value;
	}

	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.NPCs;

	public override void SetStaticDefaults()
	{
		// The approved sprite is 54x432; 432 / 54 = 8, so it is an eight-frame vertical strip,
		// matching the existing VerdantRods eight-frame precedent.
		Main.npcFrameCount[NPC.type] = 8;

		// 免疫 中毒 (the design row's 免疫 cell): the poisoned debuff is the only immunity.
		NPCID.Sets.SpecificDebuffImmunity[Type][BuffID.Poisoned] = true;
	}

	public override void SetDefaults()
	{
		base.SetDefaults();

		SpawnModBiomes = [ModContent.GetInstance<KelpCurtainBiome>().Type];
		NPC.lifeMax = 100;
		NPC.life = 100;
		NPC.damage = 30;
		NPC.defense = 4;
		NPC.knockBackResist = 0.8f;
		NPC.value = 200;
	}


	/// <summary>
	/// The neutral hover: drift toward the orbiting target with a sine wobble, damp the velocity,
	/// rotate with the horizontal speed (the VerdantRods precedent), and represent the
	/// design's water suffocation. The creature never melees on purpose, so there is no attack
	/// branch: <c>TargetClosest(false)</c> only selects the player the rod circles around.
	/// </summary>
	public override void AI()
	{
		UpdateRealCenter();
		float timeValue = (float)(Main.time * 0.014f);

		TargetClosestPlayer(false);
		if (NPC.target >= 0 && NPC.target < Main.maxPlayers)
		{
			Player target = Main.player[NPC.target];
			if (target.active && !target.dead)
			{
				TargetPos = target.Center;
			}
		}

		// 在水里会像原版陆生生物一样窒息, but it flies back out. Both conditions are checked so a
		// thin film of liquid does not trigger the drain.
		bool submerged = NPC.wet && IsCenterTileLiquid();
		if (submerged)
		{
			// Bias the hover target upward so the rod climbs out of the water ("可以正常飞出来").
			TargetPos.Y -= 220f;
		}

		if (Main.netMode != NetmodeID.MultiplayerClient)
		{
			if (submerged)
			{
				SuffocationTimer++;
				if (SuffocationTimer >= SuffocationInterval)
				{
					SuffocationTimer = 0;
					if (NPC.life > 1)
					{
						// Never below 1 life: the rod suffocates and escapes, it does not drown.
						NPC.life = Math.Max(1, NPC.life - SuffocationDamage);
						NPC.netUpdate = true;
					}
				}
			}
			else
			{
				SuffocationTimer = 0;
			}
		}

		NPC.velocity *= 0.97f;
		if (MathF.Abs(NPC.velocity.X) > 0.05f)
		{
			NPC.direction = NPC.velocity.X > 0f ? 1 : -1;
		}
		NPC.spriteDirection = NPC.direction;
		NPC.rotation = MathF.Log(MathF.Abs(NPC.velocity.X) + 1f) * 0.2f * NPC.direction * 0.05f + NPC.rotation * 0.95f;

		Vector2 aimTarget = TargetPos + new Vector2(160f * MathF.Sin(timeValue * 2f + NPC.whoAmI), -40f + 30f * MathF.Sin(timeValue * 0.15f + NPC.whoAmI));

		// 偶尔会点水: when a water source sits just below, let the drift dip toward its surface.
		// Purely cosmetic, computed from synced world state so no client-only value is written.
		if (!submerged && TryFindLiquidSurfaceBelow(out float liquidSurfaceY))
		{
			float dip = 0.5f + 0.5f * MathF.Sin(timeValue * 3f + NPC.whoAmI);
			aimTarget.Y = MathHelper.Lerp(aimTarget.Y, liquidSurfaceY, dip * 0.5f);
		}

		Vector2 toAim = aimTarget - RealCenter - NPC.velocity;
		if (toAim.Length() > 50f)
		{
			NPC.velocity += Vector2.Normalize(toAim) * 0.12f;
		}
		UpdateHitbox();
	}

	/// <summary>
	/// True when the tile at the creature's centre carries liquid, the second half of the design's
	/// submerged test.
	/// </summary>
	private bool IsCenterTileLiquid()
	{
		int tileX = (int)(RealCenter.X / 16f);
		int tileY = (int)(RealCenter.Y / 16f);
		return WorldGen.InWorld(tileX, tileY, 1) && Main.tile[tileX, tileY].LiquidAmount > 0;
	}

	/// <summary>
	/// Finds a liquid surface within a few tiles below the rod for the "occasionally skims water"
	/// flavour. Returns false when no liquid is close.
	/// </summary>
	private bool TryFindLiquidSurfaceBelow(out float surfaceY)
	{
		surfaceY = 0f;
		int tileX = (int)(RealCenter.X / 16f);
		int startTileY = (int)(RealCenter.Y / 16f);
		int endTileY = Math.Min(startTileY + 6, Main.maxTilesY - 1);
		for (int tileY = startTileY; tileY <= endTileY; tileY++)
		{
			if (!WorldGen.InWorld(tileX, tileY, 1))
			{
				break;
			}
			if (Main.tile[tileX, tileY].LiquidAmount > 0)
			{
				surfaceY = tileY * 16f;
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// 50% chance of 中毒 for 10 s (600 ticks) on the players this creature damages. tML documents
	/// <c>ModNPC.OnHitPlayer</c> as "Called on the local client only", so this is deliberately NOT
	/// wrapped in <c>Main.netMode != NetmodeID.MultiplayerClient</c>: such a guard would make the
	/// documented 50% poison dead code in multiplayer. The hook runs once on the client that owns
	/// the hit player, and <c>Player.AddBuff</c> performs its own hurt-path client -> server buff
	/// sync, exactly as <c>LargeBloodLanternGhost</c> and <c>LeafcutterAnt</c> do.
	/// </summary>
	public override void OnHitPlayer(Player target, Player.HurtInfo hurtInfo)
	{
		if (Main.rand.NextBool(2))
		{
			target.AddBuff(BuffID.Poisoned, 600);
		}
	}

	public override void HitEffect(NPC.HitInfo hit)
	{
		if (NPC.life <= 0 && !Main.dedServ)
		{
			for (int i = 0; i < 6; i++)
			{
				int dust = Dust.NewDust(RealCenter - new Vector2(27f), 54, 54, ModContent.DustType<YggdrasilCyatheaLeafDust>(), 2 * hit.HitDirection, -2f);
				if (Main.rand.NextBool())
				{
					Main.dust[dust].noGravity = true;
					Main.dust[dust].scale = 1.2f * NPC.scale;
				}
				else
				{
					Main.dust[dust].scale = 0.7f * NPC.scale;
				}
			}
		}
	}

	public override void OnKill()
	{
		for (int f = 0; f < 2; f++)
		{
			Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)), NPC.velocity + new Vector2(0, Main.rand.NextFloat(0f, 3f)).RotatedByRandom(MathHelper.TwoPi), ModContent.Find<ModGore>("Everglow/VerdantRods_Gore0").Type, NPC.scale);
			Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)), NPC.velocity + new Vector2(0, Main.rand.NextFloat(0f, 3f)).RotatedByRandom(MathHelper.TwoPi), ModContent.Find<ModGore>("Everglow/VerdantRods_Gore1").Type, NPC.scale);
			Gore.NewGore(NPC.GetSource_Death(), NPC.position + new Vector2(Main.rand.Next(NPC.width), Main.rand.Next(NPC.height)), NPC.velocity + new Vector2(0, Main.rand.NextFloat(0f, 3f)).RotatedByRandom(MathHelper.TwoPi), ModContent.Find<ModGore>("Everglow/VerdantRods_Gore2").Type, NPC.scale);
		}
	}

	/// <summary>
	/// The design row's two drops are both absent from the repository — 33% 飞棍毛发 and 11% 毒腺 —
	/// so the table is deliberately empty with no type reference (D-37/D-39). Writing a
	/// <c>ModContent.ItemType&lt;...&gt;()</c> for either would be a compile error that breaks the
	/// whole mod build; the blocker is recorded in 03-BIOLOGY.json instead.
	/// </summary>
	public override void ModifyNPCLoot(NPCLoot npcLoot)
	{
	}
}
