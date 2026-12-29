using Terraria.DataStructures;
using Terraria.GameContent.Animations;
using Terraria.GameContent.Bestiary;

namespace Everglow.Yggdrasil.Common.UniqueEnemiesTemplates;

public abstract class FlyingRod : ModNPC
{
	public override void SetStaticDefaults()
	{
		ContentSamples.NpcBestiaryRarityStars[Type] = 3;
		NPCID.Sets.NPCBestiaryDrawOffset[Type] = new() { Scale = 0.34f, PortraitScale = 0.92f };
		Main.npcFrameCount[NPC.type] = 8;
	}

	public override void SetBestiary(BestiaryDatabase database, BestiaryEntry bestiaryEntry)
	{
		bestiaryEntry.Info.Add(BestiaryDatabaseNPCsPopulator.CommonTags.SpawnConditions.Times.NightTime);
	}

	public override void SetDefaults()
	{
		Banner = Type;
		NPC.width = 240;
		NPC.height = 240;
		NPC.friendly = false;
		NPC.noGravity = true;
		NPC.aiStyle = -1;
		NPC.HitSound = SoundID.NPCHit1;
		NPC.DeathSound = SoundID.NPCDeath1;
		NPC.knockBackResist = 0.2f;
		NPC.width = 40;
		NPC.height = 40;
		RealCenter = Vector2.zeroVector;
		hitboxPositionOffset = NPC.position - RealCenter;

		NPC.lifeMax = 120;
		NPC.damage = 18;
		NPC.defense = 8;
		NPC.value = Item.buyPrice(silver: 1);
	}

	public int BodyLength = 20;

	protected Vector2 RealCenter { get; private set; }

	private Vector2 hitboxPositionOffset;

	/// <summary>
	/// The point the hover AI drifts toward, mirroring the <c>DarkGlimmeringRods</c> precedent.
	/// It starts near the creature and is re-aimed at the closest player's centre so the rod
	/// circles nearby instead of hovering in place.
	/// </summary>
	public Vector2 TargetPos = Vector2.zeroVector;

	public override void OnSpawn(IEntitySource source)
	{
		NPC.scale = Main.rand.NextFloat(0.85f, 1.15f);
		NPC.lifeMax = (int)(NPC.lifeMax * NPC.scale);
		NPC.life = NPC.lifeMax;
		BodyLength = Main.rand.Next(14, 26);
		RealCenter = NPC.Center;
		TargetPos = RealCenter + new Vector2(Main.rand.Next(-210, 210), Main.rand.Next(-210, -50));
		RealCenter = NPC.Center;
		UpdateHitbox();
	}

	public override void AI()
	{
		UpdateRealCenter();
		float timeValue = (float)(Main.time * 0.014f);
		TargetClosestPlayer();
		Player player = Main.player[NPC.target];
		if (NPC.life < NPC.lifeMax)
		{
			TargetPos = player.Center;
		}
		NPC.velocity *= 0.97f;
		NPC.rotation = MathF.Log(MathF.Abs(NPC.velocity.X) + 1) * 0.2f * NPC.direction * 0.05f + NPC.rotation * 0.95f;
		Vector2 aimTarget = TargetPos + new Vector2(210f * MathF.Sin(timeValue * 2 + NPC.whoAmI) * NPC.scale, -50f + 30f * MathF.Sin(timeValue * 0.15f + NPC.whoAmI));
		Vector2 toAim = aimTarget - RealCenter - NPC.velocity;
		if (toAim.Length() > 50)
		{
			NPC.velocity += Vector2.Normalize(toAim) * 0.15f * NPC.scale;
		}
		UpdateHitbox();
	}

	public override bool CanHitPlayer(Player target, ref int cooldownSlot)
	{
		for (int i = 0; i < BodyLength; i++)
		{
			if (GetSegmentHitbox(i).Intersects(target.Hitbox))
			{
				return true;
			}
		}
		return false;
	}

	public override bool? CanBeHitByProjectile(Projectile projectile)
	{
		if (projectile is null || !projectile.active || !projectile.friendly || projectile.owner < 0 || projectile.owner >= NPC.immune.Length || NPC.immune[projectile.owner] != 0)
		{
			return false;
		}

		for (int i = 0; i < BodyLength; i++)
		{
			if (projectile.Colliding(projectile.Hitbox, GetSegmentHitbox(i)))
			{
				return true;
			}
		}
		return false;
	}

	public override bool? CanCollideWithPlayerMeleeAttack(Player player, Item item, Rectangle meleeAttackHitbox)
	{
		for (int i = 0; i < BodyLength; i++)
		{
			if (GetSegmentHitbox(i).Intersects(meleeAttackHitbox))
			{
				return true;
			}
		}
		return false;
	}

	protected void UpdateRealCenter()
	{
		RealCenter = NPC.position - hitboxPositionOffset;
	}

	protected void TargetClosestPlayer(bool faceTarget = true)
	{
		Vector2 position = NPC.position;
		NPC.position = RealCenter - new Vector2(NPC.width / 2f, NPC.height / 2f);
		try
		{
			NPC.TargetClosest(faceTarget);
		}
		finally
		{
			NPC.position = position;
		}
	}

	protected void UpdateHitbox()
	{
		Rectangle firstSegment = GetSegmentHitbox(0);
		int left = firstSegment.Left;
		int top = firstSegment.Top;
		int right = firstSegment.Right;
		int bottom = firstSegment.Bottom;

		for (int i = 1; i < BodyLength; i++)
		{
			Rectangle segmentHitbox = GetSegmentHitbox(i);
			left = Math.Min(left, segmentHitbox.Left);
			top = Math.Min(top, segmentHitbox.Top);
			right = Math.Max(right, segmentHitbox.Right);
			bottom = Math.Max(bottom, segmentHitbox.Bottom);
		}

		NPC.width = right - left;
		NPC.height = bottom - top;
		hitboxPositionOffset = new Vector2(left, top) - RealCenter;
		NPC.position = RealCenter + hitboxPositionOffset;
	}

	private Rectangle GetSegmentHitbox(int index)
	{
		const int hitboxSize = 20;
		float offset = BodyLength * 3.75f;
		for (int i = 0; i < index; i++)
		{
			offset -= 10f * (0.5f + 0.5f * MathF.Sin(i * MathHelper.Pi / BodyLength));
		}

		Vector2 segmentCenter = RealCenter + NPC.rotation.ToRotationVector2() * offset * NPC.scale;
		return new Rectangle((int)(segmentCenter.X - hitboxSize / 2f), (int)(segmentCenter.Y - hitboxSize / 2f), hitboxSize, hitboxSize);
	}

	public override void FindFrame(int frameHeight)
	{
		NPC.frameCounter = (NPC.frameCounter + 1) % Main.npcFrameCount[Type];
	}

	public override bool PreDraw(SpriteBatch spriteBatch, Vector2 screenPos, Color drawColor)
	{
		Texture2D joints = ModContent.Request<Texture2D>(Texture).Value;
		Vector2 axis = NPC.rotation.ToRotationVector2();
		Vector2 joint = RealCenter - screenPos + axis * (BodyLength * 3.75f * NPC.scale);
		if (NPC.IsABestiaryIconDummy)
		{
			joint = NPC.Center - screenPos + axis * (BodyLength * 3.75f * NPC.scale);
		}
		int rows = Main.npcFrameCount[Type];
		for (int i = 0; i < BodyLength; i++)
		{
			float scale = NPC.scale * (0.5f + 0.5f * MathF.Sin(i * MathHelper.Pi / BodyLength));
			int row = ((int)NPC.frameCounter + i) % rows;
			Rectangle frame = joints.Frame(1, rows, 0, row);
			spriteBatch.Draw(joints, joint, frame, drawColor, NPC.rotation, frame.Size() * 0.5f, scale * 40f / frame.Width, SpriteEffects.None, 0f);
			joint -= axis * (10f * scale);
		}
		return false;
	}

	public override bool? DrawHealthBar(byte hbPosition, ref float scale, ref Vector2 position)
	{
		position = RealCenter + new Vector2(0, 8);
		return true;
	}
}
