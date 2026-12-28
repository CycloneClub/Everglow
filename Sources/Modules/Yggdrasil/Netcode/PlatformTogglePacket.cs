using Everglow.Commons.Netcode.Abstracts;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;
using Terraria.DataStructures;

namespace Everglow.Yggdrasil.Netcode;

public class PlatformTogglePacket : IPacket
{
	private int entityId;
	private bool retract;

	public static bool Request(int x, int y)
	{
		if (!TileEntity.TryGet(x, y, out TemporaryCombatPlatformEntity platform))
		{
			return false;
		}
		bool retract = Main.tile[x, y].TileFrameY == 0;
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			ModIns.PacketResolver.Send(new PlatformTogglePacket { entityId = platform.ID, retract = retract });
		}
		else
		{
			SetRetracting(platform, retract);
		}
		return true;
	}

	private static void SetRetracting(TemporaryCombatPlatformEntity platform, bool retract)
	{
		int x = platform.Position.X;
		int y = platform.Position.Y;
		var tile = Main.tile[x, y];
		tile.TileFrameY = (short)(retract ? 18 : 0);
		if (Main.netMode == NetmodeID.Server && Netplay.HasClients)
		{
			NetMessage.SendTileSquare(-1, x, y);
		}
	}

	public void Send(BinaryWriter writer)
	{
		writer.Write(entityId);
		writer.Write(retract);
	}

	public void Receive(BinaryReader reader, int whoAmI)
	{
		entityId = reader.ReadInt32();
		retract = reader.ReadBoolean();
	}

	[HandlePacket(typeof(PlatformTogglePacket))]
	public class Handler : IPacketHandler
	{
		public void Handle(IPacket packet, int whoAmI)
		{
			if (Main.netMode != NetmodeID.Server || (uint)whoAmI >= Main.maxPlayers || packet is not PlatformTogglePacket request
				|| !TileEntity.ByID.TryGetValue(request.entityId, out var entity) || entity is not TemporaryCombatPlatformEntity platform)
			{
				return;
			}
			var player = Main.player[whoAmI];
			int x = platform.Position.X;
			int y = platform.Position.Y;
			if (player.active && !player.dead && platform.IsTileValidForEntity(x, y) && player.IsInTileInteractionRange(x, y, TileReachCheckSettings.Simple))
			{
				SetRetracting(platform, request.retract);
			}
		}
	}
}
