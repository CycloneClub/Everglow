using System.Diagnostics;
using Everglow.Commons.DataStructures;
using Everglow.Commons.Graphics;
using Everglow.Commons.VFX.Scene;
using Everglow.Food.UI;
using static Terraria.GameContent.Animations.Actions.Sprites;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

[Pipeline(typeof(WCSPipeline))]
public class TemporaryCombatPlatform_Alpha_VFX : TileVFX
{
	public override CodeLayer DrawLayer => CodeLayer.PostDrawTiles;

	public float Duration;
	public float MaxDuration = 60f;

	/// <summary>
	/// 0: stable, 1: expanding, 2:shrinking
	/// </summary>
	public int State = 1;
	public int MaxDistance = 24;
	public int Timer;

	public int MaxReachLeft;
	public int MaxReachRight;

	public override void Update()
	{
		Timer++;
		var tile = Main.tile[OriginTilePos];
		if (State is 1 or 2)
		{
			MaxReachLeft = LimitReach(-1, MaxReachLeft);
			MaxReachRight = LimitReach(1, MaxReachRight);
		}
		if (State == 1)
		{
			if (tile.TileFrameY == 18)
			{
				State = 2;
			}
			float value = GetDurationValue();
			if (Duration < MaxDuration && (value * MaxDistance < MaxReachLeft || value * MaxDistance < MaxReachRight))
			{
				Duration++;
				UpdateSubPlatforms();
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
				Duration--;
				UpdateSubPlatforms();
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
			if (tile.TileFrameY == 18)
			{
				State = 2;
			}
		}
		Lighting.AddLight(Position, new Vector3(0.6f, 0.4f, 0.3f) * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f));
		base.Update();
	}

	private int LimitReach(int direction, int reach)
	{
		int limit = Math.Min(reach, MaxDistance);
		int segmentType = ModContent.TileType<TemporaryCombatPlatform_Subtile>();
		for (int distance = 1; distance <= limit; distance++)
		{
			int x = OriginTilePos.X + direction * distance;
			if (!WorldGen.InWorld(x, OriginTilePos.Y, 1))
			{
				return distance - 1;
			}
			var tile = Main.tile[x, OriginTilePos.Y];
			if (tile.HasTile && tile.TileType != segmentType && !WorldGen.CanKillTile(x, OriginTilePos.Y))
			{
				return distance - 1;
			}
		}
		return limit;
	}

	public float GetDurationValue()
	{
		return (1 - MathF.Cos(Duration / MaxDuration * MathF.PI)) * 0.5f;
	}

	public void UpdateSubPlatforms()
	{
		float value = GetDurationValue();
		for (int x = -MaxReachLeft; x <= MaxReachRight; x++)
		{
			if (x == 0)
			{
				continue;
			}
			if (Math.Abs(x) <= MaxDistance * value)
			{
				var tile = Main.tile[OriginTilePos + new Point(x, 0)];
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
				var tile = Main.tile[OriginTilePos + new Point(x, 0)];
				if (tile.HasTile && tile.TileType == ModContent.TileType<TemporaryCombatPlatform_Subtile>())
				{
					tile.HasTile = false;
					tile.TileType = TileID.Dirt;
					tile.ClearTile();
				}
			}
		}
	}

	public override void Draw()
	{
		if (!VFXManager.InScreen(Position, 64 * 16))
		{
			return;
		}
		float value = GetDurationValue();
		Texture2D tex = ModAsset.TemporaryCombatPlatform_Alpha_VFX.Value;
		Rectangle frameLeft = new Rectangle(18, 0, 16, 10);
		Rectangle frameLeftTip = new Rectangle(0, 0, 16, 10);
		Rectangle frameRight = new Rectangle(54, 0, 16, 10);
		Rectangle frameRightTip = new Rectangle(72, 0, 16, 10);
		Rectangle frameMiddle = new Rectangle(36, 0, 16, 10);
		for (int s = 1; s <= value * MaxDistance; s++)
		{
			if (value * MaxDistance - s >= 0)
			{
				Color drawColorLeft = Lighting.GetColor(OriginTilePos + new Point(-s, 0));
				Color drawColorRight = Lighting.GetColor(OriginTilePos + new Point(s, 0));
				if (s < MaxReachLeft)
				{
					if (s <= value * MaxDistance - 1)
					{
						Ins.Batch.Draw(tex, Position + new Vector2(-16 * s, -4), frameLeft, drawColorLeft, 0, frameLeft.Size() * 0.5f, 1f, SpriteEffects.None);
					}
					else
					{
						float offset = s - value * MaxDistance + 1;
						Rectangle smoothFrame = frameLeftTip;
						smoothFrame.Width = 16 - (int)(offset * 16);
						Ins.Batch.Draw(tex, Position + new Vector2(-16 * s + 8, -4), smoothFrame, drawColorLeft, 0, smoothFrame.Size() * new Vector2(1, 0.5f), 1f, SpriteEffects.None);
					}
				}
				else if (s == MaxReachLeft)
				{
					Ins.Batch.Draw(tex, Position + new Vector2(-16 * s, -4), frameLeftTip, drawColorLeft, 0, frameLeftTip.Size() * 0.5f, 1f, SpriteEffects.None);
				}
				if (s < MaxReachRight)
				{
					if (s <= value * MaxDistance - 1)
					{
						Ins.Batch.Draw(tex, Position + new Vector2(16 * s, -4), frameRight, drawColorRight, 0, frameRight.Size() * 0.5f, 1f, SpriteEffects.None);
					}
					else
					{
						float offset = s - value * MaxDistance + 1;
						Rectangle smoothFrame = frameRightTip;
						smoothFrame.X += (int)(offset * 16);
						smoothFrame.Width = 16 - (int)(offset * 16);
						Ins.Batch.Draw(tex, Position + new Vector2(16 * s - 8, -4), smoothFrame, drawColorRight, 0, smoothFrame.Size() * new Vector2(0, 0.5f), 1f, SpriteEffects.None);
					}
				}
				else if(s == MaxReachRight)
				{
					Ins.Batch.Draw(tex, Position + new Vector2(16 * s, -4), frameRightTip, drawColorRight, 0, frameRightTip.Size() * 0.5f, 1f, SpriteEffects.None);
				}
			}
		}
		Ins.Batch.Draw(tex, Position + new Vector2(0, -4), frameMiddle, Lighting.GetColor(OriginTilePos), 0, frameMiddle.Size() * 0.5f, 1f, SpriteEffects.None);
		frameMiddle.Y += 10;
		Ins.Batch.Draw(tex, Position + new Vector2(0, -4), frameMiddle, Color.White * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f), 0, frameMiddle.Size() * 0.5f, 1f, SpriteEffects.None);
	}
}
