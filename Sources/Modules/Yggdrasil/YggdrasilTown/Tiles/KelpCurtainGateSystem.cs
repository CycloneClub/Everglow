using Everglow.Yggdrasil.WorldGeneration;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class KelpCurtainGateSystem : ModSystem
{
	private KelpCurtainAccessGate_VFX fog;
	private Point? gateTop;
	private bool? appliedDowned;

	public override void ClearWorld()
	{
		RemoveFog();
		gateTop = null;
		appliedDowned = null;
	}

	public override void PreUpdateDusts()
	{
		if (Main.dedServ)
		{
			return;
		}
		if (!YggdrasilWorld.InYggdrasil)
		{
			RemoveFog();
			return;
		}
		bool downed = YggdrasilWorldSystem.DownedSquamousShell;
		if (downed && fog == null)
		{
			return;
		}
		var position = Main.Camera.ScaledPosition;
		var size = Main.Camera.ScaledSize;
		var view = new Rectangle((int)position.X, (int)position.Y, (int)size.X, (int)size.Y);
		if (UpdateFog(KelpCurtainGeneration.DefaultPassageEntrance, view, downed) is { } created)
		{
			Ins.VFXManager.Add(created);
		}
	}

	// 按整个雾区判断可见性，从竖井一侧接近时无需看见门体。仅返回需要新加入绘制队列的实例。
	private KelpCurtainAccessGate_VFX UpdateFog(Point entrance, Rectangle view, bool downed)
	{
		view.Inflate(KelpCurtainAccessGate_VFX.Margin, KelpCurtainAccessGate_VFX.Margin);
		if (fog != null)
		{
			fog.RemainingTicks = downed ? fog.RemainingTicks - 1 : KelpCurtainAccessGate_VFX.FadeTicks;
			if (!fog.Active || !view.Intersects(fog.Area) || fog.RemainingTicks <= 0)
			{
				RemoveFog();
			}
			return null;
		}

		if (downed || !view.Intersects(KelpCurtainAccessGate_VFX.GetPassageFogBounds(entrance - new Point(46, 0), entrance))
			|| FindGate(entrance) is not Point gate)
		{
			return null;
		}
		var area = KelpCurtainAccessGate_VFX.GetPassageFogBounds(gate, entrance);
		if (!view.Intersects(area))
		{
			return null;
		}
		fog = new KelpCurtainAccessGate_VFX { Area = area };
		return fog;
	}

	private void RemoveFog()
	{
		fog?.Kill();
		fog = null;
	}

	private Point? FindGate(Point entrance)
	{
		if (gateTop is Point gate && IsComplete(gate))
		{
			return gate;
		}
		for (int x = entrance.X - 46; x <= entrance.X - 9; x++)
		{
			for (int y = entrance.Y; y <= entrance.Y + 1; y++)
			{
				var top = new Point(x, y);
				if (IsComplete(top))
				{
					return gateTop = top;
				}
			}
		}
		return null;
	}

	private static bool IsComplete(Point top)
	{
		for (int row = 0; row < KelpCurtainAccessGate.OpeningHeight; row++)
		{
			if (!WorldGen.InWorld(top.X, top.Y + row))
			{
				return false;
			}
			var tile = Main.tile[top.X, top.Y + row];
			if (!tile.HasTile || tile.TileType != ModContent.TileType<KelpCurtainAccessGate>() || tile.TileFrameY != row * 18)
			{
				return false;
			}
		}
		return true;
	}

	public override void PostUpdateWorld()
	{
		bool downed = YggdrasilWorldSystem.DownedSquamousShell;
		if (appliedDowned == downed || !YggdrasilWorld.InYggdrasil)
		{
			return;
		}

		// 仅在默认直廊内找不到门时，才按实际封印位置查找。
		var gate = FindGate(KelpCurtainGeneration.DefaultPassageEntrance) ?? FindGate(KelpCurtainGeneration.ChallengerPassageEntrance);
		if (gate is Point top)
		{
			if (SetGateOpen(top, downed) && Main.netMode == NetmodeID.Server)
			{
				NetMessage.SendTileSquare(-1, top.X, top.Y, 1, KelpCurtainAccessGate.OpeningHeight);
			}
		}
		appliedDowned = downed;
	}

	private static bool SetGateOpen(Point top, bool open)
	{
		bool changed = false;
		for (int row = 0; row < KelpCurtainAccessGate.OpeningHeight; row++)
		{
			var tile = Main.tile[top.X, top.Y + row];
			if (tile.IsActuated != open)
			{
				tile.IsActuated = open;
				changed = true;
			}
		}
		return changed;
	}
}
