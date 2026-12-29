using System.Diagnostics;
using Everglow.Commons.DataStructures;
using Everglow.Commons.Graphics;
using Everglow.Commons.VFX.Scene;
using Everglow.Food.UI;
using static Terraria.GameContent.Animations.Actions.Sprites;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

[Pipeline(typeof(WCSPipeline))]
public class SkyScrapingRope_Alpha_VFX : TileVFX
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

	public int MaxReachTop;

	public override void Update()
	{
		Timer++;
		var tile = Main.tile[OriginTilePos];
		if (State == 1)
		{
			if (tile.TileFrameY == 999)
			{
				State = 2;
			}
			if (MaxReachTop > MaxDistance)
			{
				MaxReachTop = MaxDistance;
			}
			float value = GetDurationValue();
			if (Duration < MaxDuration && value * MaxDistance < MaxReachTop)
			{
				Duration++;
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
				Duration--;
				UpdateSubRopes();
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
		}
		Lighting.AddLight(Position + new Vector2(0, -GetDurationValue() * MaxDistance * 16 + 8), new Vector3(0.6f, 0.4f, 0.3f) * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f));
		base.Update();
	}

	public float GetDurationValue()
	{
		return (1 - MathF.Cos(Duration / MaxDuration * MathF.PI)) * 0.5f;
	}

	public void UpdateSubRopes()
	{
		if (!VFXManager.InScreen(Position, 64 * 16))
		{
			return;
		}
		float value = GetDurationValue();
		for (int y = 0; y <= MaxReachTop; y++)
		{
			if (y == 0)
			{
				continue;
			}
			if (Math.Abs(y) <= MaxDistance * value)
			{
				var tile = Main.tile[OriginTilePos + new Point(0, -y)];
				tile.TileType = (ushort)ModContent.TileType<SkyScrapingRope_Subtile>();
				tile.TileFrameX = 0;
				tile.TileFrameY = 0;
				if (y == 1)
				{
					tile.TileFrameY = 999;
				}
				tile.HasTile = true;
			}
			else
			{
				var tile = Main.tile[OriginTilePos + new Point(0, -y)];
				if (tile.HasTile && tile.TileType == ModContent.TileType<SkyScrapingRope_Subtile>())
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
		float value = GetDurationValue();
		Texture2D tex = ModAsset.SkyScrapingRope_Alpha_VFX.Value;
		Rectangle frame = new Rectangle(0, 18, 16, 16);
		Rectangle frameTop = new Rectangle(0, 0, 16, 16);
		Rectangle frameTopGlow = new Rectangle(16, 0, 16, 16);
		Rectangle frameBottom = new Rectangle(0, 36, 16, 18);
		for (int s = 1; s <= value * MaxDistance; s++)
		{
			if (value * MaxDistance - s >= 0)
			{
				Color drawColorLeft = Lighting.GetColor(OriginTilePos + new Point(0, -s));
				Ins.Batch.Draw(tex, Position + new Vector2(0, -16 * s + 8), frame, drawColorLeft, 0, frame.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);
			}
		}
		Vector2 topPos = Position + new Vector2(0, -value * MaxDistance * 16 + 8);
		Ins.Batch.Draw(tex, topPos, frameTop, Lighting.GetColor(topPos.ToTileCoordinates()), 0, frameTop.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);
		Ins.Batch.Draw(tex, topPos, frameTopGlow, Color.White * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f), 0, frameTopGlow.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);
		Ins.Batch.Draw(tex, Position + new Vector2(0, 10), frameBottom, Lighting.GetColor(OriginTilePos), 0, frameBottom.Size() * new Vector2(0.5f, 1f), 1f, SpriteEffects.None);
	}
}
