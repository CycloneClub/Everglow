using Everglow.Commons.VFX.Scene;
using Everglow.Yggdrasil.YggdrasilTown.Tiles.TwilightForest.RoomScenes;

namespace Everglow.Yggdrasil.YggdrasilTown.Tiles;

public class PylonSquare_SceneTile : ModTile, ISceneTile
{
	public override string Texture => Commons.ModAsset.Empty_Mod;

	public override void SetStaticDefaults()
	{
		Main.tileMergeDirt[Type] = true;
		Main.tileBlockLight[Type] = false;
		AddMapEntry(Color.Transparent);
		MinPick = int.MaxValue;
	}

	public override bool CanKillTile(int i, int j, ref bool blockDamaged) => false;

	public override bool CanExplode(int i, int j) => false;

	public void AddScene(int i, int j)
	{
		float deltaY = -204;
		AddFlag(i, j, ModAsset.PylonSquare_Flags_0.Value, new Vector2(-248, deltaY), false);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_1.Value, new Vector2(-232, deltaY), false);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_2.Value, new Vector2(-174, deltaY), false);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_3.Value, new Vector2(-154, deltaY), false);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_4.Value, new Vector2(-92, deltaY), false);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_5.Value, new Vector2(-66, deltaY), false);

		AddFlag(i, j, ModAsset.PylonSquare_Flags_0.Value, new Vector2(-248, deltaY), true);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_1.Value, new Vector2(-232, deltaY), true);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_2.Value, new Vector2(-174, deltaY), true);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_3.Value, new Vector2(-154, deltaY), true);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_4.Value, new Vector2(-92 + 16, deltaY), true);
		AddFlag(i, j, ModAsset.PylonSquare_Flags_5.Value, new Vector2(-66 + 16, deltaY), true);
	}

	public void AddFlag(int i, int j, Texture2D texture, Vector2 offset, bool flip_H)
	{
		Vector2 anchor = offset + new Vector2(-16, -8);
		if (flip_H)
		{
			anchor.X = -offset.X;
		}
		var flag_Scene = new PylonSquare_FlagsVFX { Position = new Vector2(i, j) * 16, Active = true, Visible = true, OriginTilePos = new Point(i, j), OriginTileType = TileUtils.SafeGetTile(i, j).TileType, Texture = texture, AnchorOffset = anchor, Flip_H = flip_H };
		flag_Scene.Hardness = 2f;
		Ins.VFXManager.Add(flag_Scene);
	}
}
