using Terraria.DataStructures;
using Terraria.ModLoader.IO;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

public class TemporaryCombatPlatformEntity : ModTileEntity
{
	public const int AlphaReach = 24;
	public const int BetaReach = 96;
	public const int MaxDuration = 60;

	public int Duration { get; private set; }

	public int MaxReachLeft { get; private set; }

	public int MaxReachRight { get; private set; }

	public float Extension => (1 - MathF.Cos(Duration / (float)MaxDuration * MathF.PI)) * 0.5f;

	private Point placed;

	public override bool IsTileValidForEntity(int x, int y)
	{
		var tile = Main.tile[x, y];
		return tile.HasTile && (tile.TileType == ModContent.TileType<TemporaryCombatPlatform_Alpha>() || tile.TileType == ModContent.TileType<TemporaryCombatPlatform_Beta>());
	}

	public override void Update()
	{
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			return;
		}
		var center = Position.ToPoint();
		if (!IsTileValidForEntity(center.X, center.Y))
		{
			RemoveAt(center.X, center.Y);
			return;
		}
		var tile = Main.tile[center];
		bool alpha = tile.TileType == ModContent.TileType<TemporaryCombatPlatform_Alpha>();
		int reach = alpha ? AlphaReach : BetaReach;
		int oldLeft = MaxReachLeft;
		int oldRight = MaxReachRight;
		int oldDuration = Duration;
		bool retracting = tile.TileFrameY == 18;
		MaxReachLeft = TemporaryCombatPlatform_Subtile.ScanArm(center, -1, retracting ? placed.X : reach, placed.X);
		MaxReachRight = TemporaryCombatPlatform_Subtile.ScanArm(center, 1, retracting ? placed.Y : reach, placed.Y);
		if (retracting)
		{
			if (Duration == 0)
			{
				WorldGen.KillTile(center.X, center.Y);
				if (Main.netMode == NetmodeID.Server && Netplay.HasClients)
				{
					NetMessage.SendTileSquare(-1, center.X, center.Y);
				}
				return;
			}
			Duration--;
		}
		else if (Duration < MaxDuration && Extension * reach < Math.Max(MaxReachLeft, MaxReachRight))
		{
			Duration++;
		}
		int length = (int)(Extension * reach);
		TemporaryCombatPlatform_Subtile.UpdateArm(center, -1, ref placed.X, Math.Min(length, MaxReachLeft));
		TemporaryCombatPlatform_Subtile.UpdateArm(center, 1, ref placed.Y, Math.Min(length, MaxReachRight));
		if (oldDuration != Duration || oldLeft != MaxReachLeft || oldRight != MaxReachRight)
		{
			Share();
		}
	}

	internal static void RemoveAt(int i, int j)
	{
		if (Main.netMode == NetmodeID.MultiplayerClient || !TryGet(i, j, out TemporaryCombatPlatformEntity entity))
		{
			return;
		}
		var center = new Point(i, j);
		TemporaryCombatPlatform_Subtile.UpdateArm(center, -1, ref entity.placed.X, 0);
		TemporaryCombatPlatform_Subtile.UpdateArm(center, 1, ref entity.placed.Y, 0);
		entity.Kill(i, j);
		entity.Share();
	}

	private void Share()
	{
		if (Main.netMode == NetmodeID.Server && Netplay.HasClients)
		{
			NetMessage.SendData(MessageID.TileEntitySharing, number: ID, number2: Position.X, number3: Position.Y);
		}
	}

	public override void OnNetPlace() => Share();

	public override void NetSend(BinaryWriter writer)
	{
		writer.Write((byte)Duration);
		writer.Write((ushort)MaxReachLeft);
		writer.Write((ushort)MaxReachRight);
	}

	public override void NetReceive(BinaryReader reader)
	{
		Duration = reader.ReadByte();
		MaxReachLeft = reader.ReadUInt16();
		MaxReachRight = reader.ReadUInt16();
	}

	public override void SaveData(TagCompound tag)
	{
		tag["Duration"] = Duration;
		tag["Left"] = MaxReachLeft;
		tag["Right"] = MaxReachRight;
		tag["PlacedLeft"] = placed.X;
		tag["PlacedRight"] = placed.Y;
	}

	public override void LoadData(TagCompound tag)
	{
		Duration = Math.Clamp(tag.GetInt("Duration"), 0, MaxDuration);
		MaxReachLeft = Math.Clamp(tag.GetInt("Left"), 0, BetaReach);
		MaxReachRight = Math.Clamp(tag.GetInt("Right"), 0, BetaReach);
		placed = new Point(
			Math.Clamp(tag.GetInt("PlacedLeft"), 0, MaxReachLeft),
			Math.Clamp(tag.GetInt("PlacedRight"), 0, MaxReachRight));
	}
}
