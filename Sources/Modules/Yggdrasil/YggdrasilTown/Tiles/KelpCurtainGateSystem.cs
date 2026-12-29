using Everglow.Yggdrasil.WorldGeneration;
using Terraria.Audio;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class KelpCurtainGateSystem : ModSystem
{
	private const int TransitionTicks = 30;
	private const int HoldTicks = 300;
	private KelpCurtainLayerFog_VFX fog;
	private Point? gateTop;
	private Point? activeGate;
	private int progress;
	private int remaining;
	private bool checkedSave;

	public override void ClearWorld()
	{
		RemoveFog();
		gateTop = null;
		activeGate = null;
		progress = remaining = 0;
		checkedSave = false;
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
		// 通行卡只解锁门体，通道内的雾仍在击败龙鳞古壳后消散。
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
	private KelpCurtainLayerFog_VFX UpdateFog(Point entrance, Rectangle view, bool downed)
	{
		view.Inflate(KelpCurtainLayerFog_VFX.Margin, KelpCurtainLayerFog_VFX.Margin);
		if (fog != null)
		{
			fog.RemainingTicks = downed ? fog.RemainingTicks - 1 : KelpCurtainLayerFog_VFX.FadeTicks;
			if (!fog.Active || !view.Intersects(fog.Area) || fog.RemainingTicks <= 0)
			{
				RemoveFog();
			}
			return null;
		}

		if (downed || !view.Intersects(KelpCurtainLayerFog_VFX.GetPassageFogBounds(entrance - new Point(46, 0), entrance))
			|| FindGate(entrance) is not Point gate)
		{
			return null;
		}
		var area = KelpCurtainLayerFog_VFX.GetPassageFogBounds(gate, entrance);
		if (!view.Intersects(area))
		{
			return null;
		}
		fog = new KelpCurtainLayerFog_VFX { Area = area };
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

	internal float OpenFraction(Point top) => activeGate == top ? progress / (float)TransitionTicks : 0f;

	internal bool TryOpen(Point top)
	{
		if (activeGate != null || !IsComplete(top))
		{
			return false;
		}
		activeGate = top;
		remaining = HoldTicks;
		return true;
	}

	public override void PostUpdateWorld()
	{
		if (Main.netMode != NetmodeID.SinglePlayer || !YggdrasilWorld.InYggdrasil)
		{
			return;
		}
		if (!checkedSave)
		{
			checkedSave = true;
			// 读档时已开启的门也按正常关门流程恢复，避免夹住门内的玩家。
			if (activeGate == null && FindGate(KelpCurtainGeneration.DefaultPassageEntrance) is Point saved && Main.tile[saved].IsActuated)
			{
				activeGate = saved;
				progress = TransitionTicks;
			}
		}
		if (activeGate is not Point top)
		{
			return;
		}

		bool open = Main.tile[top].IsActuated;
		var doorway = new Rectangle(top.X * 16, top.Y * 16, 16, KelpCurtainAccessGate.OpeningHeight * 16);
		if (open && doorway.Intersects(Main.LocalPlayer.Hitbox))
		{
			// 通过后立即关门，折返时重新打开。
			remaining = 1;
		}
		else if (progress == TransitionTicks && remaining > 0)
		{
			remaining--;
		}
		progress = Math.Clamp(progress + (remaining > 0 ? 1 : -1), 0, TransitionTicks);
		bool passable = progress > TransitionTicks * 0.7f;
		if (passable != open && IsComplete(top))
		{
			for (int row = 0; row < KelpCurtainAccessGate.OpeningHeight; row++)
			{
				var tile = Main.tile[top.X, top.Y + row];
				tile.IsActuated = passable;
			}
			if (!passable)
			{
				SoundEngine.PlaySound(SoundID.DoorClosed, top.ToWorldCoordinates());
			}
		}
		if (progress == 0)
		{
			activeGate = null;
		}
	}
}
