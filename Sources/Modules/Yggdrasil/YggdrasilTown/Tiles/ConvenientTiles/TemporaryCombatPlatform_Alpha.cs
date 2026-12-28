using Everglow.Commons.VFX.Scene;
using Everglow.Yggdrasil.YggdrasilTown.Items.Placeables;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.Localization;
using Terraria.ObjectData;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles.ConvenientTiles;

public class TemporaryCombatPlatform_Alpha : ModTile, ISceneTile
{
	public override void SetStaticDefaults()
	{
		// Properties
		Main.tileLighted[Type] = true;
		Main.tileFrameImportant[Type] = true;
		Main.tileSolidTop[Type] = true;
		Main.tileSolid[Type] = true;
		Main.tileNoAttach[Type] = true;
		Main.tileTable[Type] = true;
		Main.tileLavaDeath[Type] = false;
		TileID.Sets.Platforms[Type] = true;
		TileID.Sets.DisableSmartCursor[Type] = true;

		AddToArray(ref TileID.Sets.RoomNeeds.CountsAsDoor);
		AddMapEntry(new Color(0, 14, 175));

		DustType = DustID.Torch;
		AdjTiles = new int[] { TileID.Platforms };

		// Placement
		TileObjectData.newTile.CoordinateHeights = new[] { 16 };
		TileObjectData.newTile.CoordinateWidth = 16;
		TileObjectData.newTile.CoordinatePadding = 2;
		TileObjectData.newTile.StyleHorizontal = true;
		TileObjectData.newTile.StyleMultiplier = 27;
		TileObjectData.newTile.StyleWrapLimit = 27;
		TileObjectData.newTile.AnchorBottom = new AnchorData(AnchorType.None, 0, 0);
		TileObjectData.newTile.UsesCustomCanPlace = true;
		TileObjectData.newTile.LavaDeath = false;
		TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<TemporaryCombatPlatformEntity>().Generic_HookPostPlaceMyPlayer;
		TileObjectData.addTile(Type);

		LocalizedText name = CreateMapEntryName();
		AddMapEntry(new Color(96, 96, 96), name);
		RegisterItemDrop(ModContent.ItemType<TemporaryCombatPlatform_Alpha_Item>(), 0);
	}

	public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem)
	{
		base.KillTile(i, j, ref fail, ref effectOnly, ref noItem);
		if (!fail && !effectOnly)
		{
			TemporaryCombatPlatformEntity.RemoveAt(i, j);
		}
		if (fail || effectOnly || noItem || WorldGen.gen || Main.netMode == NetmodeID.MultiplayerClient)
		{
			return;
		}

		noItem = true;
		Item.NewItem(WorldGen.GetItemSource_FromTileBreak(i, j), i * 16, j * 16, 16, 16, ModContent.ItemType<TemporaryCombatPlatform_Alpha_Item>());
	}

	public void AddScene(int i, int j) => SceneVFXSystem.EnsurePersistentScene<TemporaryCombatPlatform_Alpha_VFX>(i, j, Type);

	public override bool RightClick(int i, int j) => Netcode.PlatformTogglePacket.Request(i, j);

	public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
	{
		SceneVFXSystem.EnsureScene(i, j);
		return false;
	}
}
