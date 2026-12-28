using Everglow.Commons.VFX.Scene;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

[Pipeline(typeof(WCSPipeline))]
public class TemporaryCombatPlatform_Alpha_VFX : TileVFX
{
	public override CodeLayer DrawLayer => CodeLayer.PostDrawTiles;

	private const int MaxDistance = TemporaryCombatPlatformEntity.AlphaReach;
	public int Timer;

	public override void Update()
	{
		base.Update();
		if (Active)
		{
			Timer++;
			Lighting.AddLight(Position, new Vector3(0.6f, 0.4f, 0.3f) * (MathF.Sin(Timer * 0.03f) * 0.5f + 0.5f));
		}
	}

	public override void Draw()
	{
		if (!VFXManager.InScreen(Position, (MaxDistance + 1) * 16)
			|| !TileEntity.TryGet(OriginTilePos.X, OriginTilePos.Y, out TemporaryCombatPlatformEntity platform))
		{
			return;
		}
		float value = platform.Extension;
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
				if (s < platform.MaxReachLeft)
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
				else if (s == platform.MaxReachLeft)
				{
					Ins.Batch.Draw(tex, Position + new Vector2(-16 * s, -4), frameLeftTip, drawColorLeft, 0, frameLeftTip.Size() * 0.5f, 1f, SpriteEffects.None);
				}
				if (s < platform.MaxReachRight)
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
				else if(s == platform.MaxReachRight)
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
