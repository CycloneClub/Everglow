using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Utilities;
using Terraria.GameContent;

namespace Everglow.Commons.Mechanics.Quest.Presentation.Icons;

public class NPCQuestIcon : QuestIconBase
{
	private readonly string _tooltip;

	private NPCQuestIcon(int type, string tooltip)
	{
		NPCType = type;
		_tooltip = tooltip;
	}

	public int NPCType { get; }

	public override string Tooltip => string.IsNullOrWhiteSpace(_tooltip) ? QuestText.NPCTypeName(NPCType) : _tooltip;

	// 未提供图鉴预览时绘制静态首帧。
	public override void Draw(SpriteBatch spriteBatch, Rectangle destinationRectangle, Color color, float baseScale)
	{
		AssetUtils.LoadVanillaNPCTexture(NPCType);
		var texture = TextureAssets.Npc[NPCType].Value;
		var frameRect = texture.Frame(verticalFrames: Main.npcFrameCount[NPCType]);
		var origin = frameRect.Size() / 2;
		float scale = GetTextureScale(destinationRectangle, frameRect, baseScale) * baseScale;
		spriteBatch.Draw(texture, destinationRectangle.Center(), frameRect, color, 0, origin, scale, SpriteEffects.None, 0);
	}

	public static NPCQuestIcon Create(int nPCType, string tooltip = null)
	{
		if ((uint)nPCType >= TextureAssets.Npc.Length)
		{
			throw new InvalidDataException();
		}

		return new NPCQuestIcon(nPCType, tooltip);
	}
}
