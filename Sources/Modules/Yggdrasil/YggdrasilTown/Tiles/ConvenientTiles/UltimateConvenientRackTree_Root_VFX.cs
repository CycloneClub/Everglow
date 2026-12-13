using Everglow.Commons.VFX.Scene;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

[Pipeline(typeof(WCSPipeline))]
public class UltimateConvenientRackTree_Root_VFX : TileVFX
{
	public override CodeLayer DrawLayer => CodeLayer.PostDrawTiles;

	public float Duration;
	public float MaxDuration = 60f;

	public float[] SubDuration = new float[6];

	/// <summary>
	/// 0: stable, 1: expanding, 2:shrinking
	/// </summary>
	public int State = 1;

	public int MaxJointCount = 0;
	public int MaxDistance_X = 96;

	public int MaxDistance_Y = 96;
	public int Timer;

	public int MaxReachTop;

	public override void Update()
	{
		Timer++;
		MaxJointCount = (MaxReachTop - 22) / 24 + 1;
		MaxReachTop = Math.Min(MaxDistance_Y, GetMaxReachTop(OriginTilePos));
		var tile = Main.tile[OriginTilePos];
		if (State == 1)
		{
			if (tile.TileFrameY == 999)
			{
				State = 2;
			}
			float value = GetDurationValue();
			if (!AllPlatformReachedMax())
			{
				if (Duration < MaxDuration && value * MaxDistance_Y < MaxReachTop)
				{
					Duration++;
				}
				UpdateSubRopes();
			}
			else
			{
				State = 0;
			}
		}
		if (State == 2)
		{
			if (tile.TileFrameY == 0)
			{
				State = 1;
			}
			if (Duration > 0)
			{
				UpdateSubRopes();
				if (AllPlatformReached0())
				{
					Duration--;
				}
			}
			else
			{
				State = 0;
				WorldGen.KillTile(OriginTilePos.X, OriginTilePos.Y);
				Active = false;
			}
		}
		if (State == 0)
		{
			if (tile.TileFrameY == 999)
			{
				State = 2;
			}

			if (Duration < MaxDuration)
			{
				float value = GetDurationValue();
				if (value * MaxDistance_Y < MaxReachTop)
				{
					State = 1;
				}
			}
			if (!AllPlatformReachedMax())
			{
				State = 1;
			}
		}
		Lighting.AddLight(Position + new Vector2(0, -GetDurationValue() * MaxDistance_Y * 16 + 8), new Vector3(1.2f, 0f, 0f) * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f));
		base.Update();
	}

	public bool AllPlatformReached0()
	{
		for (int i = 0; i < MaxJointCount; i++)
		{
			if (SubDuration[i] > 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool AllPlatformReachedMax()
	{
		for (int i = 0; i < MaxJointCount; i++)
		{
			if (!PlatformReachedMax(i))
			{
				return false;
			}
		}
		return true;
	}

	public bool PlatformReachedMax(int index)
	{
		if (index < 0 || index >= SubDuration.Length)
		{
			return false;
		}
		Point point = OriginTilePos + new Point(0, -((index + 1) * 24 + 2));
		float value = GetSubDurationValue(index);
		int maxReachLeft = GetMaxReachLeft(point);
		int maxReachRight = GetMaxReachRight(point);
		return SubDuration[index] >= MaxDuration || (value * MaxDistance_X >= maxReachLeft && value * MaxDistance_X >= maxReachRight);
	}

	public float GetDurationValue(bool nextStep = false)
	{
		float duration = Duration;
		if (nextStep)
		{
			duration += 1;
		}
		return (1 - MathF.Cos(duration / MaxDuration * MathF.PI)) * 0.5f;
	}

	public float GetSubDurationValue(int index)
	{
		return index < 0 || index >= SubDuration.Length ? -1f : (1 - MathF.Cos(SubDuration[index] / MaxDuration * MathF.PI)) * 0.5f;
	}

	public void UpdateSubRopes()
	{
		if (!VFXManager.InScreen(Position, 64 * 16))
		{
			return;
		}
		float value = GetDurationValue(true);
		for (int y = 0; y <= MaxReachTop; y++)
		{
			if (y == 0)
			{
				continue;
			}
			var tile = Main.tile[OriginTilePos + new Point(0, -y)];
			if (Math.Abs(y) <= MaxDistance_Y * value)
			{
				if (y % 24 != 22)
				{
					tile.TileType = (ushort)ModContent.TileType<SkyScrapingRope_Subtile>();
					tile.TileFrameX = 0;
					tile.TileFrameY = 0;
					if (y == 1)
					{
						tile.TileFrameY = 999;
					}
				}
				else
				{
					tile.TileType = (ushort)ModContent.TileType<UltimateConvenientRackTree_Joint>();
					UpdateSubPlatforms((y + 2) / 24 - 1);
				}
				tile.HasTile = true;
			}
			else
			{
				if (tile.HasTile && (tile.TileType == ModContent.TileType<SkyScrapingRope_Subtile>() || tile.TileType == ModContent.TileType<UltimateConvenientRackTree_Joint>()))
				{
					tile.HasTile = false;
					tile.TileType = TileID.Dirt;
					tile.ClearTile();
				}
			}
		}
	}

	public void UpdateSubPlatforms(int index)
	{
		if (index < 0 || index >= SubDuration.Length)
		{
			return;
		}

		Point point = OriginTilePos + new Point(0, -(index + 1) * 24 + 2);
		float value = GetSubDurationValue(index);
		int maxReachLeft = GetMaxReachLeft(point);
		int maxReachRight = GetMaxReachRight(point);
		float distance = value * MaxDistance_X;
		if (State == 1)
		{
			if (SubDuration[index] < MaxDuration && (distance <= maxReachLeft || distance <= maxReachRight))
			{
				SubDuration[index]++;
			}
		}
		if (State == 2 && SubDuration[index] > 0)
		{
			SubDuration[index]--;
		}
		for (int x = -maxReachLeft; x <= maxReachRight; x++)
		{
			if (x == 0)
			{
				continue;
			}
			if (Math.Abs(x) <= MaxDistance_X * value)
			{
				var tile = Main.tile[point + new Point(x, 0)];
				tile.TileType = (ushort)ModContent.TileType<TemporaryCombatPlatform_Subtile>();
				tile.TileFrameX = 0;
				tile.TileFrameY = 0;
				if (Math.Abs(x) == 1)
				{
					tile.TileFrameY = 18;
				}
				tile.HasTile = true;
			}
			else
			{
				var tile = Main.tile[point + new Point(x, 0)];
				if (tile.HasTile && tile.TileType == ModContent.TileType<TemporaryCombatPlatform_Subtile>())
				{
					tile.HasTile = false;
					tile.TileType = TileID.Dirt;
					tile.ClearTile();
				}
			}
		}
	}

	public static int GetMaxReachLeft(Point point)
	{
		int count = 0;
		int x0 = point.X - 1;
		int y0 = point.Y;
		if (x0 > Main.maxTilesX || x0 < 0)
		{
			return count;
		}
		if (y0 > Main.maxTilesY || y0 < 0)
		{
			return count;
		}
		var tile0 = TileUtils.SafeGetTile(x0, y0);
		bool continuePlatform = tile0.TileType == ModContent.TileType<TemporaryCombatPlatform_Subtile>() && tile0.HasTile;
		while (!TileUtils.SafeGetTile(x0, y0).HasTile || continuePlatform)
		{
			if (continuePlatform)
			{
				var tile1 = TileUtils.SafeGetTile(x0, y0);
				continuePlatform = tile1.TileType == ModContent.TileType<TemporaryCombatPlatform_Subtile>() && tile1.HasTile;
				if (!continuePlatform && tile1.HasTile)
				{
					break;
				}
			}
			if (x0 < 0)
			{
				break;
			}
			x0--;
			count++;
		}
		return count;
	}

	public static int GetMaxReachRight(Point point)
	{
		int count = 0;
		int x0 = point.X + 1;
		int y0 = point.Y;
		if (x0 > Main.maxTilesX || x0 < 0)
		{
			return count;
		}
		if (y0 > Main.maxTilesY || y0 < 0)
		{
			return count;
		}
		var tile0 = TileUtils.SafeGetTile(x0, y0);
		bool continuePlatform = tile0.TileType == ModContent.TileType<TemporaryCombatPlatform_Subtile>() && tile0.HasTile;
		while (!TileUtils.SafeGetTile(x0, y0).HasTile || continuePlatform)
		{
			if (continuePlatform)
			{
				var tile1 = TileUtils.SafeGetTile(x0, y0);
				continuePlatform = tile1.TileType == ModContent.TileType<TemporaryCombatPlatform_Subtile>() && tile1.HasTile;
				if (!continuePlatform && tile1.HasTile)
				{
					break;
				}
			}
			if (x0 < 0)
			{
				break;
			}
			x0++;
			count++;
		}
		return count;
	}

	public static int GetMaxReachTop(Point point)
	{
		int count = 0;
		int x0 = point.X;
		int y0 = point.Y - 1;
		if (x0 > Main.maxTilesX || x0 < 0)
		{
			return count;
		}
		if (y0 > Main.maxTilesY || y0 < 0)
		{
			return count;
		}
		var tile0 = TileUtils.SafeGetTile(x0, y0);
		bool continueRope = (tile0.TileType == ModContent.TileType<SkyScrapingRope_Subtile>() || tile0.TileType == ModContent.TileType<UltimateConvenientRackTree_Joint>()) && tile0.HasTile;
		while (!TileUtils.SafeGetTile(x0, y0).HasTile || continueRope)
		{
			if (continueRope)
			{
				var tile1 = TileUtils.SafeGetTile(x0, y0);
				continueRope = (tile1.TileType == ModContent.TileType<SkyScrapingRope_Subtile>() || tile1.TileType == ModContent.TileType<UltimateConvenientRackTree_Joint>()) && tile1.HasTile;
				if (!continueRope && tile1.HasTile)
				{
					break;
				}
			}
			if (y0 < 0)
			{
				break;
			}
			y0--;
			count++;
		}
		return count;
	}

	public override void Draw()
	{
		float value = GetDurationValue();
		Texture2D tex = ModAsset.UltimateConvenientRackTree_VFX.Value;
		Rectangle frame = new Rectangle(126, 18, 16, 16);
		Rectangle frameTop = new Rectangle(126, 0, 16, 16);
		Rectangle frameTopGlow = new Rectangle(144, 0, 16, 16);
		Rectangle frameBottom = new Rectangle(126, 36, 16, 18);
		for (int s = 1; s <= value * MaxDistance_Y; s++)
		{
			if (value * MaxDistance_Y - s >= 0)
			{
				Color drawColorLeft = Lighting.GetColor(OriginTilePos + new Point(0, -s));
				Ins.Batch.Draw(tex, Position + new Vector2(0, -16 * s + 8), frame, drawColorLeft, 0, frame.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);
			}
		}
		Vector2 topPos = Position + new Vector2(0, -value * MaxDistance_Y * 16 + 8);
		Ins.Batch.Draw(tex, topPos, frameTop, Lighting.GetColor(topPos.ToTileCoordinates()), 0, frameTop.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);
		Ins.Batch.Draw(tex, topPos, frameTopGlow, Color.White * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f), 0, frameTopGlow.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);
		Ins.Batch.Draw(tex, Position + new Vector2(0, 10), frameBottom, Lighting.GetColor(OriginTilePos), 0, frameBottom.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);

		Rectangle frameLeft = new Rectangle(36, 0, 16, 10);
		Rectangle frameLeftTip = new Rectangle(0, 0, 16, 10);
		Rectangle frameLeftLight = new Rectangle(18, 0, 16, 10);
		Rectangle frameRight = new Rectangle(72, 0, 16, 10);
		Rectangle frameRightLight = new Rectangle(90, 0, 16, 10);
		Rectangle frameRightTip = new Rectangle(108, 0, 16, 10);
		for (int t = 1; t <= value * MaxDistance_Y; t++)
		{
			if (t % 24 == 22)
			{
				Point point = OriginTilePos + new Point(0, -t);
				Vector2 platPos = point.ToWorldCoordinates();
				float value_platform = GetSubDurationValue((t + 2) / 24 - 1);
				for (int s = 1; s <= value_platform * MaxDistance_X; s++)
				{
					if (value_platform * MaxDistance_X - s >= 0)
					{
						Color drawColorLeft = Lighting.GetColor(point + new Point(-s, 0));
						Color drawColorRight = Lighting.GetColor(point + new Point(s, 0));
						int MaxReachLeft = GetMaxReachLeft(point);
						int MaxReachRight = GetMaxReachRight(point);
						if (s < MaxReachLeft)
						{
							if (s <= value_platform * MaxDistance_X - 1)
							{
								if (s % 18 != 9)
								{
									Ins.Batch.Draw(tex, platPos + new Vector2(-16 * s, -4), frameLeft, drawColorLeft, 0, frameLeft.Size() * 0.5f, 1f, SpriteEffects.None);
								}
								else
								{
									Ins.Batch.Draw(tex, platPos + new Vector2(-16 * s, -4), frameLeftLight, drawColorLeft, 0, frameLeftLight.Size() * 0.5f, 1f, SpriteEffects.None);
									Lighting.AddLight(platPos + new Vector2(-16 * s, -4), new Vector3(1f, 0.75f, 0.6f));
								}
							}
							else
							{
								float offset = s - value_platform * MaxDistance_X + 1;
								Rectangle smoothFrame = frameLeftTip;
								smoothFrame.Width = 16 - (int)(offset * 16);
								Ins.Batch.Draw(tex, platPos + new Vector2(-16 * s + 8, -4), smoothFrame, drawColorLeft, 0, smoothFrame.Size() * new Vector2(1, 0.5f), 1f, SpriteEffects.None);
							}
						}
						else if (s == MaxReachLeft)
						{
							Ins.Batch.Draw(tex, platPos + new Vector2(-16 * s, -4), frameLeftTip, drawColorLeft, 0, frameLeftTip.Size() * 0.5f, 1f, SpriteEffects.None);
						}
						if (s < MaxReachRight)
						{
							if (s <= value_platform * MaxDistance_X - 1)
							{
								if (s % 18 != 9)
								{
									Ins.Batch.Draw(tex, platPos + new Vector2(16 * s, -4), frameRight, drawColorRight, 0, frameRight.Size() * 0.5f, 1f, SpriteEffects.None);
								}
								else
								{
									Ins.Batch.Draw(tex, platPos + new Vector2(16 * s, -4), frameRightLight, drawColorRight, 0, frameRightLight.Size() * 0.5f, 1f, SpriteEffects.None);
									Lighting.AddLight(platPos + new Vector2(16 * s, -4), new Vector3(1f, 0.75f, 0.6f));
								}
							}
							else
							{
								float offset = s - value_platform * MaxDistance_X + 1;
								Rectangle smoothFrame = frameRightTip;
								smoothFrame.X += (int)(offset * 16);
								smoothFrame.Width = 16 - (int)(offset * 16);
								Ins.Batch.Draw(tex, platPos + new Vector2(16 * s - 8, -4), smoothFrame, drawColorRight, 0, smoothFrame.Size() * new Vector2(0, 0.5f), 1f, SpriteEffects.None);
							}
						}
						else if (s == MaxReachRight)
						{
							Ins.Batch.Draw(tex, platPos + new Vector2(16 * s, -4), frameRightTip, drawColorRight, 0, frameRightTip.Size() * 0.5f, 1f, SpriteEffects.None);
						}
					}
				}
				Rectangle frameMiddle = new Rectangle(54, 0, 16, 10);
				Ins.Batch.Draw(tex, platPos + new Vector2(0, -4), frameMiddle, Lighting.GetColor(platPos.ToTileCoordinates()), 0, frameMiddle.Size() * 0.5f, 1f, SpriteEffects.None);
				frameMiddle.Y += 10;
				Ins.Batch.Draw(tex, platPos + new Vector2(0, -4), frameMiddle, Color.White * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f), 0, frameMiddle.Size() * 0.5f, 1f, SpriteEffects.None);
				Lighting.AddLight(platPos + new Vector2(0, -4), new Vector3(1.2f, 0f, 0f) * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f));
				// UpdateSubPlatforms(OriginTilePos + new Point(0, -t));
			}
		}
	}
}
