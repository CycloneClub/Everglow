using Everglow.Food.Buffs.VanillaFoodBuffs;
using Terraria.DataStructures;
using Terraria.Localization;
using Terraria.ModLoader.IO;

namespace Everglow.Food.Buffs;

public class FoodBuffGlobalNPC : GlobalNPC
{
	public bool IsBossServant { get; private set; }

	public override bool InstancePerEntity => true;

	public override void OnSpawn(NPC npc, IEntitySource source)
	{
		IsBossServant = !npc.boss && source is EntitySource_Parent { Entity: NPC { boss: true } };
	}

	public override void SendExtraAI(NPC npc, BitWriter bitWriter, BinaryWriter binaryWriter)
	{
		bitWriter.WriteBit(IsBossServant);
	}

	public override void ReceiveExtraAI(NPC npc, BitReader bitReader, BinaryReader binaryReader)
	{
		IsBossServant = bitReader.ReadBit();
	}

	public override void OnKill(NPC npc)
	{
		if (npc.HasBuff(ModContent.BuffType<CherryBuff>()))
		{
			// SoundEngine.PlaySound(SoundID.DD2_ExplosiveTrapExplode);
			// Projectile.NewProjectile(npc.GetSource_Death("CherryBuff"), npc.Center, Vector2.Zero, ModContent.ProjectileType<BombShakeWave>(), 0, 0, npc.whoAmI, 0.4f, 2f);
			float k1 = Math.Clamp(npc.velocity.Length(), 1, 3);
			float k2 = Math.Clamp(npc.velocity.Length(), 6, 10);
			float k0 = 1f / 4 * k2;
			for (int j = 0; j < 16 * k0; j++)
			{
				// Vector2 v0 = new Vector2(Main.rand.NextFloat(9, 11f), 0).RotatedByRandom(6.283) * k1;
				// int dust1 = Dust.NewDust(npc.Center - Vector2.Normalize(v0).RotatedBy(Math.PI / 4) * 32, 0, 0, ModContent.DustType<MothSmog>(), Vector2.Normalize(v0).X * 5, Vector2.Normalize(v0).Y * 10, 100, default, Main.rand.NextFloat(5.1f, 7.5f));
				// Main.dust[dust1].alpha = (int)(Main.dust[dust1].scale * 25);
				// Main.dust[dust1].rotation = Main.rand.NextFloat(0, 6.283f);
			}
			foreach (NPC target in Main.npc)
			{
				if (target != npc)
				{
					float Dis = (target.Center - npc.Center).Length();
					if (Dis < 250)
					{
						if (!target.dontTakeDamage && !target.friendly && target.active)
						{
							target.AddBuff(ModContent.BuffType<CherryBuff>(), 1800);
							target.StrikeNPC(new NPC.HitInfo()
							{
								Damage = Main.rand.Next(80, 160) - target.defense,
								Knockback = Main.rand.Next(8, 24),
								HitDirection = 0,
								Crit = Main.rand.NextBool(22, 33),
							});
						}
					}
				}
			}
			CombatText.NewText(npc.Hitbox, Color.HotPink, Language.GetTextValue("Mods.Everglow.Common.FoodSystem.Khan"));
			npc.DelBuff(npc.FindBuffIndex(ModContent.BuffType<CherryBuff>()));
		}
	}
}
