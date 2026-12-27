using Everglow.Commons.VFX.Scene;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

[Pipeline(typeof(WCSPipeline))]
public class KelpCurtainAccessGate_VFX : TileVFX
{
	public override CodeLayer DrawLayer => CodeLayer.PostDrawTiles;

	public float OpeningTimer;

	public float OpeningTimeMax = 30;

	public float CoolingTimer;

	public Dictionary<int, Rectangle> PlayersHitboxOld = new Dictionary<int, Rectangle>();

	public int GateHeight = 1;

	public override void Update()
	{
		base.Update();
		Position = OriginTilePos.ToWorldCoordinates();
		var tile = TileUtils.SafeGetTile(OriginTilePos);
		for (int h = 1; h < 1000; h++)
		{
			var barrierTile = TileUtils.SafeGetTile(OriginTilePos + new Point(0, h));
			if (barrierTile.HasTile && (!barrierTile.HasTile || barrierTile.TileType != ModContent.TileType<KelpCurtainAccessGate_Barrier>()))
			{
				GateHeight = h;
				break;
			}
		}

		// Magic number
		if (tile.TileFrameY == 768)
		{
			CoolingTimer = 300;
			tile.TileFrameY = 0;
		}
		if (CoolingTimer > 0)
		{
			if (OpeningTimer > 0)
			{
				OpeningTimer--;
			}
			else
			{
				CoolingTimer--;
			}

			Rectangle frame = new Rectangle((int)Position.X - 8, (int)Position.Y, 16, GateHeight * 16);
			foreach (var k in PlayersHitboxOld.Keys)
			{
				if (Main.player[k] is not null && frame.Intersects(PlayersHitboxOld[k]) && !frame.Intersects(Main.player[k].Hitbox))
				{
					CoolingTimer = 0;
				}
			}
			PlayersHitboxOld = new Dictionary<int, Rectangle>();
			foreach (var player in Main.player)
			{
				if (frame.Intersects(player.Hitbox))
				{
					PlayersHitboxOld.Add(player.whoAmI, player.Hitbox);
				}
			}
		}
		else
		{
			if (OpeningTimer < OpeningTimeMax)
			{
				OpeningTimer++;
			}
		}
		if (OpeningTimer >= OpeningTimeMax * 0.3f)
		{
			for (int h = 1; h < GateHeight; h++)
			{
				var barrierTile = TileUtils.SafeGetTile(OriginTilePos + new Point(0, h));
				barrierTile.TileType = (ushort)ModContent.TileType<KelpCurtainAccessGate_Barrier>();
				barrierTile.HasTile = true;
			}
		}
		else
		{
			for (int h = 1; h < GateHeight; h++)
			{
				var barrierTile = TileUtils.SafeGetTile(OriginTilePos + new Point(0, h));
				if (barrierTile.HasTile && barrierTile.TileType == ModContent.TileType<KelpCurtainAccessGate_Barrier>())
				{
					barrierTile.HasTile = false;
				}
			}
		}
	}

	public override void Draw()
	{
		Ins.Batch.Draw(Texture, Position, null, Color.White, 0f, Vector2.Zero, 1f, SpriteEffects.None);
	}
}
