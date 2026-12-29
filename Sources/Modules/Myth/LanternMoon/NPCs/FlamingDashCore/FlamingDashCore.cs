using Everglow.Commons.Utilities;
using Everglow.Myth.Common;
using Everglow.Myth.LanternMoon.Projectiles.DashCore;
using Terraria.Audio;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;

namespace Everglow.Myth.LanternMoon.NPCs.FlamingDashCore;

[AutoloadBossHead]
public class FlamingDashCore : ModNPC
{
	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 5;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Scale = 1f, PortraitScale = 1.5f };
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.Add(LanternMoonNPC.DefaultBackground);
	}

	public override void SetDefaults()
	{
		NPC.damage = 180;
		NPC.lifeMax = 1560000;
		NPC.width = 40;
		NPC.height = 40;
		NPC.defense = 0;
		NPC.value = 200000;
		NPC.aiStyle = -1;
		NPC.boss = true;
		NPC.knockBackResist = 0f;
		NPC.dontTakeDamage = false;
		NPC.noGravity = true;
		NPC.noTileCollide = true;
		NPC.HitSound = SoundID.NPCHit3;
		NPCID.Sets.TrailingMode[NPC.type] = 0;
		NPCID.Sets.TrailCacheLength[NPC.type] = 60;
		if (!Main.dedServ)
		{
			Music = MusicLoader.GetMusicSlot(ModIns.Mod, ModAsset.DashCore_Path);
		}
	}

	public static int Shine = 0;
	public static Color ColorShine = new Color(0, 0, 0, 0);
	private Vector2 pos960;
	private int freq = 36;

	public override void AI()
	{
		float Str = 1;
		NPC.TargetClosest(false);
		Player player = Main.player[NPC.target];
		NPC.localAI[0] += 1;
		if (NPC.localAI[0] <= 15)
		{
			sca = NPC.localAI[0] / 15f;
		}
		else
		{
			sca = 1;
		}
		NPC.color.R = (byte)(NPC.color.R * 0.94f + aimcolor.R * 0.06f);
		NPC.color.G = (byte)(NPC.color.G * 0.94f + aimcolor.G * 0.06f);
		NPC.color.B = (byte)(NPC.color.B * 0.94f + aimcolor.B * 0.06f);
		NPC.color.A = (byte)(NPC.color.A * 0.94f + aimcolor.A * 0.06f);
		nPCOldColor[0] = NPC.color;
		for (int f = nPCOldColor.Length - 1; f > 0; f--)
		{
			nPCOldColor[f] = nPCOldColor[f - 1];
		}
		Vector2 Vadd = NPC.velocity - NPC.oldVelocity;
		float theta = Vector2.Dot(Vadd.SafeNormalize(Vector2.Zero), NPC.velocity.SafeNormalize(Vector2.Zero)) + 1f;
		nPCOldWidth[0] = 20 * theta;
		for (int f = nPCOldWidth.Length - 1; f > 0; f--)
		{
			nPCOldWidth[f] = nPCOldWidth[f - 1];
		}
		if (Shine > 0)
		{
			Shine -= 1;
		}
		else
		{
			Shine = 0;
		}
		if (NPC.localAI[0] <= 150)
		{
			aimcolor = Color.Red;
			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.localAI[0] == 100)
			{
				NPC.NewNPC(null, (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<RedCore>());
			}
		}// 教程
		if (NPC.localAI[0] > 180 && NPC.localAI[0] <= 360)
		{
			aimcolor = new Color(0, 255, 17);
			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.localAI[0] == 250)
			{
				NPC.NewNPC(null, (int)NPC.Center.X, (int)NPC.Center.Y, ModContent.NPCType<GreenCore>());
			}
		}// 教程
		if (NPC.localAI[0] > 360 && NPC.localAI[0] <= 540)
		{
			aimcolor = new Color(129, 4, 224);
		}

		if (NPC.localAI[0] > 540 && NPC.localAI[0] <= 690)
		{
			aimcolor = new Color(255, 204, 0);
		}

		if (NPC.localAI[0] <= 690)
		{
			Vector2 v = player.Center + new Vector2((float)Math.Sin(NPC.localAI[0] / 40f) * 500f, (float)Math.Sin((NPC.localAI[0] + 200) / 40f) * 50f - 150) - NPC.Center;
			if (NPC.velocity.Length() < 9f)
			{
				NPC.velocity += Vector2.Normalize(v) * 0.35f;
			}

			NPC.velocity *= 0.96f;
		}// 教程

		if (NPC.localAI[0] > 690 && NPC.localAI[0] <= 920)
		{
			if (NPC.localAI[0] <= 880)
			{
				if (Math.Abs(60 - NPC.localAI[0] % 60) < 15)
				{
					aimcolor = new Color(0, 255, 17);
				}
				else
				{
					aimcolor = Color.Red;
				}
			}
			else
			{
				aimcolor = new Color(255, 157, 0);
			}
			if (NPC.localAI[0] % 60 == 42)
			{
				aimPos = new Vector2(0, -400).RotatedByRandom(6.283);
			}

			// 颜色
			Vector2 v0 = player.Center + aimPos - NPC.Center;
			Vector2 v1 = player.Center + aimPos - NPC.Center + Vector2.Normalize(v0) * 60;
			var v2 = Vector2.Normalize(v1);
			if (NPC.velocity.Length() < 129f)
			{
				NPC.velocity += v2;
			}

			NPC.velocity *= 0.95f;

			// 动作
			if (NPC.localAI[0] == 700)
			{
				Shine = 3;
				ColorShine = NPC.color;

				// MythContentPlayer mplayer = Terraria.Main.player[Terraria.Main.myPlayer].GetModPlayer<MythContentPlayer>();
				// mplayer.Shake = 3;
				// ScreenShaker mplayer = Main.player[Main.myPlayer].GetModPlayer<ScreenShaker>();
				// mplayer.FlyCamPosition = new Vector2(0, 56).RotatedByRandom(6.283);
				ShakerManager.AddShaker(UndirectedShakerInfo.Create(Main.LocalPlayer.Center, 56));

				if ((player.Center - NPC.Center).Length() > 100)
				{
					Str = 100 / (player.Center - NPC.Center).Length();
				}

				// mplayer.DirFlyCamPosStrength = Str; //Using Direct FlyCamPosition because FlyCamPosition itself being used causes errors (see ScreenShaker ModPlayer) ~Setnour6
				ShakerManager.AddShaker(UndirectedShakerInfo.Create(Main.LocalPlayer.Center, Str));
				SoundEngine.PlaySound(SoundID.Item36, NPC.Center); // 特效
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					Vector2 vn = new Vector2(0, -20).RotatedBy(NPC.localAI[0] / 90d);
					for (int h = 0; h < 6; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 3d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<RedFlame0>(), dam, 0f, -1, 0, 0);
					}
					for (int h = 0; h < 6; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 3d * Math.PI + 0.15);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.7f, ModContent.ProjectileType<GreenFlame0Little>(), dam, 0f, -1, 0, 0);
						vm = vn.RotatedBy(h / 3d * Math.PI - 0.15);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.7f, ModContent.ProjectileType<GreenFlame0Little>(), dam, 0f, -1, 0, 0);
						vm = vn.RotatedBy(h / 3d * Math.PI + 0.25);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.6f, ModContent.ProjectileType<GreenFlame0Little>(), dam, 0f, -1, 0, 0);
						vm = vn.RotatedBy(h / 3d * Math.PI - 0.25);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.6f, ModContent.ProjectileType<GreenFlame0Little>(), dam, 0f, -1, 0, 0);
					}
				}
			}
			if (NPC.localAI[0] == 760)
			{
				Shine = 3;
				ColorShine = new Color(255, 60, 0);

				// MythContentPlayer mplayer = Terraria.Main.player[Terraria.Main.myPlayer].GetModPlayer<MythContentPlayer>();
				// mplayer.Shake = 3;
				ScreenShaker mplayer = Main.player[Main.myPlayer].GetModPlayer<ScreenShaker>();
				mplayer.FlyCamPosition = new Vector2(0, 56).RotatedByRandom(6.283);
				if ((player.Center - NPC.Center).Length() > 100)
				{
					Str = 100 / (player.Center - NPC.Center).Length();
				}

				mplayer.DirFlyCamPosStrength = Str;
				SoundEngine.PlaySound(SoundID.Item36, NPC.Center); // 特效
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					Vector2 vn = new Vector2(0, -20).RotatedBy(NPC.localAI[0] / 90d);
					for (int h = 0; h < 6; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 3d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<RedFlame0Split>(), dam, 0f, -1, 0, 0);
					}
					for (int h = 0; h < 6; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 3d * Math.PI + 0.15);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.7f, ModContent.ProjectileType<RedFlame0Little>(), dam, 0f, -1, 0, 0);
						vm = vn.RotatedBy(h / 3d * Math.PI - 0.15);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.7f, ModContent.ProjectileType<GreenFlame0Little>(), dam, 0f, -1, 0, 0);
						vm = vn.RotatedBy(h / 3d * Math.PI + 0.25);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.6f, ModContent.ProjectileType<RedFlame0Little>(), dam, 0f, -1, 0, 0);
						vm = vn.RotatedBy(h / 3d * Math.PI - 0.25);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm * 0.6f, ModContent.ProjectileType<GreenFlame0Little>(), dam, 0f, -1, 0, 0);
					}
				}
			}
			if (NPC.localAI[0] == 820)
			{
				Shine = 3;
				ColorShine = new Color(255, 60, 0);

				// MythContentPlayer mplayer = Terraria.Main.player[Terraria.Main.myPlayer].GetModPlayer<MythContentPlayer>();
				// mplayer.Shake = 3;
				ScreenShaker mplayer = Main.player[Main.myPlayer].GetModPlayer<ScreenShaker>();
				mplayer.FlyCamPosition = new Vector2(0, 56).RotatedByRandom(6.283);
				if ((player.Center - NPC.Center).Length() > 100)
				{
					Str = 100 / (player.Center - NPC.Center).Length();
				}

				mplayer.DirFlyCamPosStrength = Str;
				SoundEngine.PlaySound(SoundID.Item36, NPC.Center); // 特效
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					Vector2 vn = new Vector2(0, -14).RotatedBy(NPC.localAI[0] / 90d);
					for (int h = 0; h < 3; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 1.5d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<RedFlame1Split>(), dam, 0f, -1, 0, 0);
					}
					for (int h = 0; h < 3; h++)
					{
						Vector2 vm = vn.RotatedBy((h + 0.5) / 1.5d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<GreenFlame1Split>(), dam, 0f, -1, 0, 0);
					}
				}
			}
			if (NPC.localAI[0] == 880)
			{
				Shine = 3;
				ColorShine = new Color(255, 60, 0);

				// MythContentPlayer mplayer = Terraria.Main.player[Terraria.Main.myPlayer].GetModPlayer<MythContentPlayer>();
				// mplayer.Shake = 3;
				ScreenShaker mplayer = Main.player[Main.myPlayer].GetModPlayer<ScreenShaker>();
				mplayer.FlyCamPosition = new Vector2(0, 56).RotatedByRandom(6.283);
				if ((player.Center - NPC.Center).Length() > 100)
				{
					Str = 100 / (player.Center - NPC.Center).Length();
				}

				mplayer.DirFlyCamPosStrength = Str;
				SoundEngine.PlaySound(SoundID.Item36, NPC.Center); // 特效
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					Vector2 vn = new Vector2(0, -17).RotatedBy(NPC.localAI[0] / 90d);
					for (int h = 0; h < 12; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 12d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<GreenFlame0Little>(), dam, 0f, -1, 0, 0);
					}
					for (int h = 12; h < 24; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 12d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<RedFlame0Little>(), dam, 0f, -1, 0, 0);
					}
				}
			}
			if (NPC.localAI[0] == 894)
			{
				Shine = 3;
				ColorShine = NPC.color;

				// MythContentPlayer mplayer = Terraria.Main.player[Terraria.Main.myPlayer].GetModPlayer<MythContentPlayer>();
				// mplayer.Shake = 3;
				ScreenShaker mplayer = Main.player[Main.myPlayer].GetModPlayer<ScreenShaker>();
				mplayer.FlyCamPosition = new Vector2(0, 56).RotatedByRandom(6.283);
				if ((player.Center - NPC.Center).Length() > 100)
				{
					Str = 100 / (player.Center - NPC.Center).Length();
				}

				mplayer.DirFlyCamPosStrength = Str; // 特效
				SoundEngine.PlaySound(SoundID.Item36, NPC.Center);
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					for (int h = 0; h < 36; h++)
					{
						Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 14f), 24f)).RotatedByRandom(6.283);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<YellowFlame0>(), dam, 0f, -1, 0, 0);
						vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 14f), 24f)).RotatedByRandom(6.283);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<BrownFlame0>(), dam, 0f, -1, 0, 0);
					}
				}
			}

			// 弹幕
		}// 红绿花火
		if (NPC.localAI[0] > 920 && NPC.localAI[0] <= 1880)
		{
			/*if (NPC.localAI[0] <= 880)
                {
                    if (Math.Abs(60 - NPC.localAI[0] % 60) < 15)
                    {
                        Aimcolor = new Color(0, 255, 17);
                    }
                    else
                    {
                        Aimcolor = Color.Red;
                    }
                }
                else
                {
                    Aimcolor = new Color(255, 157, 0);
                }*/
			if (NPC.localAI[0] <= 960)
			{
				aimPos = new Vector2(0, -400);
			}
			else
			{
				double kd = (NPC.localAI[0] - 960) / 120d;
				aimPos = new Vector2(0, (float)(-270 + Math.Sin(kd * 2) * 50)).RotatedBy(kd * kd);
			}

			// 颜色
			Vector2 v0 = player.Center + aimPos - NPC.Center;
			Vector2 v1 = player.Center + aimPos - NPC.Center - Vector2.Normalize(v0) * 60;
			Vector2 v2 = v1 / 40f;
			if (NPC.velocity.Length() < 729f)
			{
				NPC.velocity += v2;
			}

			NPC.velocity *= 0.95f;

			// 动作
			if (NPC.localAI[0] >= 930)
			{
				/*Shine = 3;
                    ColorShine = Color.White;
                    MythContentPlayer mplayer = Terraria.Main.player[Terraria.Main.myPlayer].GetModPlayer<MythContentPlayer>();
                    mplayer.Shake = 3;
                    float Str = 1;
                    if ((player.Center - NPC.Center).Length() > 100)
                    {
                        Str = 100 / (player.Center - NPC.Center).Length();
                    }
                    mplayer.ShakeStrength = Str;
                    SoundEngine.PlaySound(SoundID.Item36, NPC.Center);//特效*/
				double kd = (NPC.localAI[0] - 960) / 60d;
				Vector2 vn = new Vector2(0, (float)(-kd * 260)).RotatedBy(kd * kd + Math.Sin(NPC.localAI[0] / 20d) * 5);
				if (NPC.localAI[0] == 960)
				{
					pos960 = NPC.Center;
				}

				if (Main.netMode != NetmodeID.MultiplayerClient && NPC.localAI[0] % 8 == 2 && NPC.localAI[0] > 960 && NPC.localAI[0] < 1400)
				{
					for (int h = 0; h < 6; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 3d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), pos960 + vm, Vector2.Zero, ModContent.ProjectileType<BlueFlame1Boom>(), dam, 0f, -1, (float)(h / 3d * Math.PI + NPC.localAI[0] / 35d), 0);
					}
				}
				if (Main.netMode != NetmodeID.MultiplayerClient && NPC.localAI[0] == 934)
				{
					for (int h = 0; h < 4; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 2d * Math.PI);
						Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<RedFlame2Split>(), dam, 0f, -1, 0, 0);
					}
				}
				if (NPC.localAI[0] == 934)
				{
					freq = 24;
				}

				if (NPC.localAI[0] >= 1200 && NPC.localAI[0] % 7 == 0)
				{
					if (freq > 2)
					{
						freq--;
					}
				}
				if (NPC.localAI[0] >= 1200 && NPC.localAI[0] % freq == 0)
				{
					// Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, NPC.velocity / Freq, ModContent.ProjectileType<YellowToRedFlame0Little>(), Dam, 0f, player.whoAmI, 0, 0);
					// if (NPC.localAI[0] == 1200 && player.ownedProjectileCounts[ModContent.ProjectileType<GoldDashLine>()] < 2)
					// {
					// Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(0, 350), new Vector2(8, 0), ModContent.ProjectileType<GoldDashLine>(), Dam, 0f, player.whoAmI, 0, 0);
					// Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(0, -350), new Vector2(-8, 0), ModContent.ProjectileType<GoldDashLine>(), Dam, 0f, player.whoAmI, 0, 0);
					// }
				}
			}

			// if (EverglowConfig.DebugMode)
			// Main.NewText(Main.MouseWorld.ToString(), 255, 0, 0);
		}// 红绿花火
		if (NPC.localAI[0] > 1820 && NPC.localAI[0] <= 2560)// 蓝黄风车
		{
			if (Math.Abs(60 - NPC.localAI[0] % 60) < 15)
			{
				aimcolor = new Color(0, 131, 255);
			}
			else
			{
				aimcolor = new Color(255, 204, 0);
			}

			// 颜色
			if (NPC.localAI[0] < 1500)
			{
				if (NPC.localAI[0] % 100 == 2)
				{
					aimPos = new Vector2(0, -400);
				}

				Vector2 v0 = player.Center + aimPos - NPC.Center;
				Vector2 v1 = player.Center + aimPos - NPC.Center + Vector2.Normalize(v0) * 60;
				var v2 = Vector2.Normalize(v1);
				if (NPC.velocity.Length() < 129f)
				{
					NPC.velocity += v2;
				}

				NPC.velocity *= 0.95f;
			}
			else
			{
				NPC.velocity *= 0.92f;
			}

			// 动作
			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.localAI[0] == 1940)
			{
				Vector2 vn = new Vector2(0, -6).RotatedBy(NPC.localAI[0] / 90d);
				for (int h = 0; h < 6; h++)
				{
					Vector2 vm = vn.RotatedBy(h / 3d * Math.PI);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(-100, 0), vm, ModContent.ProjectileType<YellowFlame0Little>(), dam, 0f, -1, 0, 0);
				}
				for (int h = 0; h < 6; h++)
				{
					Vector2 vm = vn.RotatedBy(h / 3d * Math.PI);
					Projectile.NewProjectile(NPC.GetSource_FromAI(), player.Center + new Vector2(100, 0), vm, ModContent.ProjectileType<BlueFlame0Little>(), dam, 0f, -1, 0, 0);
				}
				NPC.NewNPC(null, (int)(player.Center.X + 100), (int)player.Center.Y, ModContent.NPCType<BlueCore>());
				NPC.NewNPC(null, (int)(player.Center.X - 100), (int)player.Center.Y, ModContent.NPCType<YellowCore>());
			}
			if (Main.netMode != NetmodeID.MultiplayerClient && NPC.localAI[0] > 1990)
			{
				if (NPC.localAI[0] % 5 == 0)
				{
					double FireRot = (NPC.localAI[0] - 1990) / 2d;
					double TFireRot = Math.Pow(1.01d, FireRot);
					Vector2 vn = new Vector2(0, -12).RotatedBy(TFireRot);
					Vector2 vn2 = new Vector2(0, -16).RotatedBy(-TFireRot);
					for (int h = 0; h < 5; h++)
					{
						Vector2 vm = vn.RotatedBy(h / 2.5d * Math.PI);
						int f = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<YellowFlame0Little>(), dam, 0f, -1, 15, 0);
						Main.projectile[f].timeLeft = 100;
					}
					for (int h = 0; h < 5; h++)
					{
						Vector2 vm = vn2.RotatedBy(h / 2.5d * Math.PI);
						int f = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<BlueFlame0Little>(), dam, 0f, -1, 15, 0);
						Main.projectile[f].timeLeft = 100;
					}
				}
				if (Main.masterMode)
				{
					if (NPC.localAI[0] % 20 == 0)
					{
						double FireRot = (NPC.localAI[0] - 1990) / 2d;
						double TFireRot = Math.Pow(1.01d, FireRot);
						Vector2 vn = new Vector2(0, -16).RotatedBy(TFireRot);
						Vector2 vn2 = new Vector2(0, -16).RotatedBy(-TFireRot);
						for (int h = 0; h < 5; h++)
						{
							Vector2 vm = vn.RotatedBy(h / 2.5d * Math.PI);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<YellowFlame0>(), dam, 0f, -1, 15, 0);
						}
						for (int h = 0; h < 5; h++)
						{
							Vector2 vm = vn2.RotatedBy(h / 2.5d * Math.PI);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<BlueFlame0>(), dam, 0f, -1, 15, 0);
						}
					}
				}
			}

			// 弹幕
		}// 蓝黄花火
		if (NPC.localAI[0] > 2560 && NPC.localAI[0] <= 2860)
		{
			if (Math.Abs(60 - NPC.localAI[0] % 60) < 15)
			{
				if (NPC.localAI[0] >= 2550 && NPC.localAI[0] <= 2610)
				{
					aimcolor = new Color(224, 3, 0);
				}

				if (NPC.localAI[0] >= 2610 && NPC.localAI[0] <= 2670)
				{
					aimcolor = new Color(129, 4, 224);
				}

				if (NPC.localAI[0] >= 2670 && NPC.localAI[0] <= 2730)
				{
					aimcolor = new Color(196, 125, 129);
				}

				if (NPC.localAI[0] >= 2730 && NPC.localAI[0] <= 2790)
				{
					aimcolor = new Color(255, 204, 0);
				}

				if (NPC.localAI[0] >= 2790 && NPC.localAI[0] <= 2850)
				{
					aimcolor = new Color(225, 186, 96);
				}
			}
			else
			{
				aimcolor = Color.Red;
			}
			if (NPC.localAI[0] % 60 == 2)
			{
				aimPos = new Vector2(0, -500).RotatedByRandom(6.283);
			}

			// 颜色
			Vector2 v0 = player.Center + aimPos - NPC.Center;
			Vector2 v1 = player.Center + aimPos - NPC.Center + Vector2.Normalize(v0) * 60;
			var v2 = Vector2.Normalize(v1);
			if (NPC.velocity.Length() < 129f)
			{
				NPC.velocity += v2 * 2;
			}

			NPC.velocity *= 0.95f;

			// 动作
			if (NPC.localAI[0] % 60 == 0)
			{
				Shine = 3;
				ColorShine = NPC.color;

				// MythContentPlayer mplayer = Terraria.Main.player[Terraria.Main.myPlayer].GetModPlayer<MythContentPlayer>();
				// mplayer.Shake = 3;
				ScreenShaker mplayer = Main.player[Main.myPlayer].GetModPlayer<ScreenShaker>();
				mplayer.FlyCamPosition = new Vector2(0, 56).RotatedByRandom(6.283);
				if ((player.Center - NPC.Center).Length() > 100)
				{
					Str = 100 / (player.Center - NPC.Center).Length();
				}

				mplayer.DirFlyCamPosStrength = Str;
				SoundEngine.PlaySound(SoundID.Item36, NPC.Center); // 特效
				if (Main.netMode != NetmodeID.MultiplayerClient)
				{
					if (NPC.localAI[0] >= 2550 && NPC.localAI[0] <= 2610)
					{
						for (int h = 0; h < 72; h++)
						{
							Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 14f), 24f)).RotatedByRandom(6.283);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<BrownFlame0>(), dam, 0f, -1, 0, 0);
						}
						for (int h = 0; h < 24; h++)
						{
							Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 7f), 12f)).RotatedByRandom(6.283);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<RedFlame0Little>(), dam, 0f, -1, 0, 0);
						}
					}
					if (NPC.localAI[0] >= 2610 && NPC.localAI[0] <= 2670)
					{
						for (int h = 0; h < 72; h++)
						{
							Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 14f), 24f)).RotatedByRandom(6.283);
							int d = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<PurpleGreenFlame0>(), dam, 0f, -1, 0, 0);
							Main.projectile[d].timeLeft = Main.rand.Next(170, 190);
						}
					}
					if (NPC.localAI[0] >= 2670 && NPC.localAI[0] <= 2730)
					{
						float SqY = Main.rand.NextFloat(0.3f, 1f);
						float RandomA = Main.rand.NextFloat(0, 6.283f);
						for (int h = 0; h < 30; h++)
						{
							float Fx = (float)(Math.Sin(h / 30d * Math.PI) * (1 - SqY) + 0.5f);
							Vector2 vm = new Vector2(0, 30).RotatedBy(h / 15d * Math.PI);
							Vector2 vn = (vm * SqY).RotatedBy(RandomA);
							int f = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vn, ModContent.ProjectileType<GreenFlame0>(), dam, 0f, -1, 0, 0);
							Main.projectile[f].scale = Fx;
						}
						for (int h = 0; h < 24; h++)
						{
							Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 7f), 12f)).RotatedByRandom(6.283);
							Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<PinkFlame0>(), dam, 0f, -1, 0, 0);
						}
					}
					if (NPC.localAI[0] >= 2730 && NPC.localAI[0] <= 2790)
					{
						for (int h = 0; h < 72; h++)
						{
							Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 14f), 24f)).RotatedByRandom(6.283);
							int d = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<YellowFlame0Shine>(), dam, 0f, -1, 0, 0);
							Main.projectile[d].timeLeft = Main.rand.Next(170, 190);
						}
					}
					if (NPC.localAI[0] >= 2790 && NPC.localAI[0] <= 2850)
					{
						for (int h = 0; h < 8; h++)
						{
							Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 14f), 24f)).RotatedByRandom(6.283);
							int d = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<GreenFlame0Split>(), dam, 0f, -1, 0, 0);
							Main.projectile[d].timeLeft = Main.rand.Next(170, 190);
						}
						for (int h = 0; h < 8; h++)
						{
							Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(0f, 14f), 24f)).RotatedByRandom(6.283);
							int d = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center, vm, ModContent.ProjectileType<RedFlame0Split>(), dam, 0f, -1, 0, 0);
							Main.projectile[d].timeLeft = Main.rand.Next(170, 190);
						}
					}
				}
			}

			// 弹幕
		}// 五连炸
		if (NPC.localAI[0] > 2860 && NPC.localAI[0] <= 3700)// 蓝漩涡
		{
			aimcolor = new Color(0, 0, 255);

			// 颜色
			if (NPC.localAI[0] < 2900)
			{
				if (NPC.localAI[0] % 100 == 2)
				{
					aimPos = new Vector2(-200, -300);
				}

				Vector2 v0 = player.Center + aimPos - NPC.Center;
				Vector2 v1 = player.Center + aimPos - NPC.Center + Vector2.Normalize(v0) * 60;
				var v2 = Vector2.Normalize(v1);
				if (NPC.velocity.Length() < 129f)
				{
					NPC.velocity += v2;
				}

				NPC.velocity *= 0.95f;
			}
			else
			{
				NPC.velocity *= 0.92f;
			}

			// 动作
			if (NPC.localAI[0] >= 2940 && NPC.localAI[0] < 3040)
			{
				Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(150, 1000f), 1001f)).RotatedByRandom(6.283);
				float VLength = vm.Length() - 149.99f;

				// int d = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + vm, vm.RotatedBy(Math.PI * 1.5) / 10000000f * VLength, ModContent.ProjectileType<BlueStarTrail>(), Dam, 0f, player.whoAmI, 0, 0);
				// Main.projectile[d].timeLeft = Main.rand.Next(536, 618);
				// for (int f = 0; f < Main.projectile.Length; f++)
				// {
				// if (Main.projectile[f].type == ModContent.ProjectileType<BlueStarTrail>())
				// {
				// Main.projectile[f].velocity *= 0.97f;
				// Vector2 v0 = NPC.Center - Main.projectile[f].Center;
				// float VL0 = 150f / (v0.Length() + 150f);
				// Main.projectile[f].position += Vector2.Normalize(v0).RotatedBy(VL0 * Math.PI) * (VL0 + 1) * SwirlSpeed;
				// }
				// }
				swirlSpeed += 0.01f;
			}
			if (NPC.localAI[0] >= 3040 && NPC.localAI[0] < 3200)
			{
				Vector2 vm = new Vector2(0, Main.rand.NextFloat(Main.rand.NextFloat(150, 1000f), 1001f)).RotatedByRandom(6.283);
				float VLength = vm.Length() - 149.99f;

				// int d = Projectile.NewProjectile(NPC.GetSource_FromAI(), NPC.Center + vm, vm.RotatedBy(Math.PI * 1.5) / 10000000f * VLength, ModContent.ProjectileType<BlueStarTrail>(), Dam, 0f, player.whoAmI, 0, 0);
				// Main.projectile[d].timeLeft = Main.rand.Next(536, 618);
				// for (int f = 0; f < Main.projectile.Length; f++)
				// {
				// if (Main.projectile[f].type == ModContent.ProjectileType<BlueStarTrail>())
				// {
				// Main.projectile[f].velocity *= 0.97f;
				// Vector2 v0 = NPC.Center - Main.projectile[f].Center;
				// if (v0.Length() < 200)
				// {
				// if (Main.projectile[f].timeLeft > 90)
				// Main.projectile[f].timeLeft = 80;
				// }
				// float VL0 = 150f / (v0.Length() + 150f);
				// Main.projectile[f].position += Vector2.Normalize(v0).RotatedBy(VL0 * Math.PI) * (VL0 + 1) * SwirlSpeed;
				// }
				// }
				if (swirlSpeed < 8)
				{
					swirlSpeed += 0.15f;
				}
				else
				{
					swirlSpeed = 8f;
				}
			}
			if (NPC.localAI[0] == 3200)
			{
				for (int f = 0; f < Main.projectile.Length; f++)
				{
					// if (Main.projectile[f].type == ModContent.ProjectileType<BlueStarTrail>())
					// Main.projectile[f].timeLeft = Main.rand.Next(46, 62);
				}
			}
			if (NPC.localAI[0] >= 3200)
			{
				for (int f = 0; f < Main.projectile.Length; f++)
				{
					// if (Main.projectile[f].type == ModContent.ProjectileType<BlueStarTrail>())
					// Main.projectile[f].timeLeft = Main.rand.Next(46, 62);
				}
				for (int f = 0; f < Main.projectile.Length; f++)
				{
					// if (Main.projectile[f].type == ModContent.ProjectileType<BlueStarTrail>())
					// {
					// Main.projectile[f].velocity *= 0.97f;
					// Vector2 v0 = NPC.Center - Main.projectile[f].Center;
					// float VL0 = 150f / (v0.Length() + 150f);
					// Main.projectile[f].position += Vector2.Normalize(v0).RotatedBy(VL0 * Math.PI) * (VL0 + 1) * SwirlSpeed;
					// }
				}
				swirlSpeed *= 0.96f;
			}

			// 弹幕
		}// 蓝黄花火
		if (NPC.localAI[0] > 3800)// 清零
		{
			NPC.localAI[0] = 600;
		}
	}

	private float swirlSpeed = 0;
	private int dam = 110;
	private Vector2 aimPos = Vector2.Zero;
	private Color aimcolor = new Color(0, 0, 0, 0);
	private Color[] nPCOldColor = new Color[70];
	private float[] nPCOldWidth = new float[70];
	private float sca;
	private DashCoreVertexInfo[] rainbowTrail;
	private Vertex2D[] lightTrail;

	private void DrawBestiary(SpriteBatch spriteBatch, Vector2 center)
	{
		var light = ModAsset.LightEffect.Value;
		var core = ModAsset.FlamingDashCore_Head_Boss.Value;
		float time = (float)NPC.frameCounter * 0.04f;
		float pulse = 1f + MathF.Sin(time * 2f) * 0.1f;
		float scale = NPC.scale * pulse;
		spriteBatch.Draw(core, center, null, Color.White, 0f, core.Size() * 0.5f, scale, SpriteEffects.None, 0f);
		for (int i = 0; i < 4; i++)
		{
			float angle = i * MathHelper.PiOver4 + time * 0.5f;
			var color = i % 2 == 0 ? new Color(255, 105, 30, 0) : new Color(255, 210, 85, 0);
			spriteBatch.Draw(light, center, null, color * 0.65f, angle, light.Size() * 0.5f, scale * 0.32f, SpriteEffects.None, 0f);
		}
	}

	public override void FindFrame(int frameHeight)
	{
		NPC.frameCounter++;
	}

	private int GetTrailLength()
	{
		int length = 0;
		while (length + 1 < NPC.oldPos.Length && NPC.oldPos[length + 1] != Vector2.Zero)
		{
			length++;
		}
		return length;
	}

	public override void PostAI()
	{
		int length = GetTrailLength();
		float brightness = (255 - NPC.alpha) / 50f * Math.Min(NPC.localAI[0] / 100f, 1f);
		for (int i = 1; i <= length; i++)
		{
			float intensity = brightness * (1f - i / (float)length);
			Lighting.AddLight(NPC.oldPos[i], 1.2f * intensity, 0.7f * intensity, 0f);
		}
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		Vector2 center = NPC.Center - screenPos;
		if (NPC.IsABestiaryIconDummy)
		{
			DrawBestiary(spriteBatch, center);
			return false;
		}

		int length = GetTrailLength();
		if (length < 2)
		{
			DrawCore(spriteBatch, center);
			return false;
		}

		BuildTrailVertices(screenPos, length);
		int primitiveCount = length * 2 - 1;
		var state = spriteBatch.GetState().Value;
		var device = spriteBatch.GraphicsDevice;
		var texture1 = device.Textures[1];
		var texture2 = device.Textures[2];
		var sampler1 = device.SamplerStates[1];
		var sampler2 = device.SamplerStates[2];
		spriteBatch.End();
		spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Additive, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.ZoomMatrix);
		DrawRainbowTrail(device, screenPos, primitiveCount);
		spriteBatch.End();
		device.Textures[1] = texture1;
		device.Textures[2] = texture2;
		device.SamplerStates[1] = sampler1;
		device.SamplerStates[2] = sampler2;

		spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.AlphaBlend, SamplerState.PointClamp, DepthStencilState.Default, RasterizerState.CullNone, null, Main.GameViewMatrix.TransformationMatrix);
		DrawCore(spriteBatch, center);
		device.Textures[0] = Commons.ModAsset.Metero.Value;
		device.DrawUserPrimitives(PrimitiveType.TriangleStrip, lightTrail, 0, primitiveCount);
		spriteBatch.End();
		spriteBatch.Begin(state);
		return false;
	}

	private void BuildTrailVertices(Vector2 screenPos, int length)
	{
		// 两条拖尾共用尖端和法线，各自保留原有的宽度和纹理坐标。
		rainbowTrail ??= new DashCoreVertexInfo[NPC.oldPos.Length * 2 - 1];
		lightTrail ??= new Vertex2D[NPC.oldPos.Length * 2 - 1];
		Vector2 offset = NPC.Size * 0.5f;
		Vector2 tip = NPC.oldPos[1] + offset + NPC.velocity.SafeNormalize(Vector2.Zero) * 30f;
		float previousHue = Main.rgbToHsl(nPCOldColor[length]).X;
		rainbowTrail[0] = new DashCoreVertexInfo(tip, Color.White, new Vector4(0, 0.5f, 1, previousHue));
		lightTrail[0] = new Vertex2D(tip - screenPos, new Color(NPC.color.R, NPC.color.G, NPC.color.B, 0), new Vector3(0, 0.5f, 1));

		for (int i = 1; i <= length; i++)
		{
			int index = i * 2 - 1;
			Vector2 position = NPC.oldPos[i] + offset;
			Vector2 delta = NPC.oldPos[i - 1] - NPC.oldPos[i];
			Vector2 normal = new Vector2(-delta.Y, delta.X).SafeNormalize(Vector2.Zero);
			Color color = nPCOldColor[i];
			float hue = Main.rgbToHsl(color).X;
			float edgeHue = Math.Abs(hue - previousHue) > 200f / 360f ? previousHue : hue;
			previousHue = hue;

			float factor = i / (float)NPC.oldPos.Length;
			float u = MathF.Sqrt(factor);
			float w = MathHelper.Lerp(1f, 0.05f, factor);
			Color tint = Color.Lerp(Color.White, Color.Red, factor);
			Vector2 edge = normal * nPCOldWidth[i];
			rainbowTrail[index] = new DashCoreVertexInfo(position + edge, tint, new Vector4(u, 1, w, edgeHue));
			rainbowTrail[index + 1] = new DashCoreVertexInfo(position - edge, tint, new Vector4(u, 0, w, hue));

			factor = i / (float)length;
			w = MathHelper.Lerp(1f, 0.05f, factor);
			color.A = 0;
			edge = normal * 12f;
			lightTrail[index] = new Vertex2D(position + edge - screenPos, color, new Vector3(factor, 1, w));
			lightTrail[index + 1] = new Vertex2D(position - edge - screenPos, color, new Vector3(factor, 0, w));
		}
	}

	private void DrawRainbowTrail(GraphicsDevice device, Vector2 screenPos, int primitiveCount)
	{
		var effect = ModAsset.TrailRainbow.Value;
		var projection = Matrix.CreateOrthographicOffCenter(0, Main.screenWidth, Main.screenHeight, 0, 0, 1);
		var model = Matrix.CreateTranslation(new Vector3(-screenPos, 0)) * Main.GameViewMatrix.ZoomMatrix;
		effect.Parameters["uTransform"].SetValue(model * projection);
		effect.Parameters["uTime"].SetValue(-(float)Main.timeForVisualEffects * 0.012f);
		device.Textures[0] = ModAsset.HeatMap_Rainbow.Value;
		device.Textures[1] = ModAsset.FogTraceGamma2.Value;
		device.Textures[2] = ModAsset.FogTraceBeta3.Value;
		device.SamplerStates[0] = SamplerState.PointWrap;
		device.SamplerStates[1] = SamplerState.PointWrap;
		device.SamplerStates[2] = SamplerState.PointWrap;
		effect.CurrentTechnique.Passes[0].Apply();
		device.DrawUserPrimitives(PrimitiveType.TriangleStrip, rainbowTrail, 0, primitiveCount);
	}

	private void DrawCore(SpriteBatch spriteBatch, Vector2 center)
	{
		float x = (float)NPC.frameCounter * 0.01f;
		float k = (float)(Math.Sin(x + Math.Sin(x) * 6) * (0.95 + Math.Sin(x + 0.24 + Math.Sin(x))) + 3) / 30f;
		float m = (float)(Math.Sin(x + Math.Tan(x) * 6) * (0.95 + Math.Cos(x + 0.24 + Math.Sin(x))) + 3) / 30f;
		var light = ModAsset.LightEffect.Value;
		var origin = light.Size() * 0.5f;
		var color = new Color(NPC.color.R, NPC.color.G, NPC.color.B, 0) * 0.4f;
		float scale = 2.4f * sca;
		spriteBatch.Draw(light, center, null, color, 0f, origin, k * scale, SpriteEffects.None, 0f);
		spriteBatch.Draw(light, center, null, color, MathHelper.PiOver2, origin, k * scale, SpriteEffects.None, 0f);
		spriteBatch.Draw(light, center, null, color, MathHelper.PiOver4 * 3f, origin, m * scale, SpriteEffects.None, 0f);
		spriteBatch.Draw(light, center, null, color, MathHelper.PiOver4, origin, m * scale, SpriteEffects.None, 0f);
		spriteBatch.Draw(light, center, null, color, x * 6f, origin, (m + k) * scale, SpriteEffects.None, 0f);
		spriteBatch.Draw(light, center, null, color, -x * 6f, origin, MathF.Sqrt(m * m + k * k) * scale, SpriteEffects.None, 0f);
	}

	public struct DashCoreVertexInfo : IVertexType
	{
		private static VertexDeclaration _vertexDeclaration = new VertexDeclaration(new VertexElement[3]
		{
			new VertexElement(0, VertexElementFormat.Vector2, VertexElementUsage.Position, 0),
			new VertexElement(8, VertexElementFormat.Color, VertexElementUsage.Color, 0),
			new VertexElement(12, VertexElementFormat.Vector4, VertexElementUsage.TextureCoordinate, 0),
		});

		public Vector2 Position;
		public Color Color;
		public Vector4 TexCoord;

		public DashCoreVertexInfo(Vector2 position, Color color, Vector4 texCoord)
		{
			Position = position;
			Color = color;
			TexCoord = texCoord;
		}

		public VertexDeclaration VertexDeclaration
		{
			get
			{
				return _vertexDeclaration;
			}
		}
	}
}
