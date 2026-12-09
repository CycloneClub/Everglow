using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Everglow.Commons.Utilities;
using ReLogic.Content;
using Terraria.GameContent;

namespace Everglow.Commons.Mechanics.Quest.Core;

/// <summary>任务提示页上的一张静态图像。</summary>
public sealed class QuestClue
{
	public enum Alignment
	{
		Center,
		Bottom,
	}

	private readonly Texture2D texture;
	private readonly Func<Texture2D> getTexture;
	private readonly int? npcType;
	private readonly int frame;

	public QuestClue(Texture2D texture, Rectangle? source = null, Alignment align = Alignment.Center, bool fill = false)
	{
		ArgumentNullException.ThrowIfNull(texture);
		this.texture = texture;
		Source = source;
		Align = align;
		Fill = fill;
	}

	public QuestClue(Asset<Texture2D> texture, Rectangle? source = null, Alignment align = Alignment.Center, bool fill = false)
		: this(() => texture.Value, source, align, fill)
	{
		ArgumentNullException.ThrowIfNull(texture);
	}

	public QuestClue(Func<Texture2D> texture, Rectangle? source = null, Alignment align = Alignment.Center, bool fill = false)
	{
		ArgumentNullException.ThrowIfNull(texture);
		getTexture = texture;
		Source = source;
		Align = align;
		Fill = fill;
	}

	public QuestClue(int npcType, int frame = 0)
	{
		this.npcType = npcType;
		this.frame = frame;
	}

	public Rectangle? Source { get; }

	public Alignment Align { get; }

	public bool Fill { get; }

	public Texture2D Texture
	{
		get
		{
			if (npcType is not int type)
			{
				return getTexture is null ? texture : getTexture();
			}

			if ((uint)type >= TextureAssets.Npc.Length || frame < 0)
			{
				return null;
			}

			AssetUtils.LoadVanillaNPCTexture(type);
			return TextureAssets.Npc[type]?.Value;
		}
	}

	internal Rectangle GetSourceRectangle(Texture2D texture)
	{
		if (npcType is not int type)
		{
			return Source is Rectangle source ? Rectangle.Intersect(source, texture.Bounds) : texture.Bounds;
		}

		if (NPCLoader.GetNPC(type) is INPCQuestIconFrameProvider provider)
		{
			return Rectangle.Intersect(provider.GetQuestIconFrame(frame), texture.Bounds);
		}

		int count = Main.npcFrameCount[type];
		return frame < count ? texture.Frame(verticalFrames: count, frameY: frame) : Rectangle.Empty;
	}
}
