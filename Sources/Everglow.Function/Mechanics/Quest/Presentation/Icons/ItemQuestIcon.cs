using Everglow.Commons.Utilities;
using Terraria.GameContent;

namespace Everglow.Commons.Mechanics.Quest.Presentation.Icons;

public class ItemQuestIcon : QuestIconBase
{
	private ItemQuestIcon()
	{
	}

	private int itemType;
	private string tooltip;

	public int ItemType => itemType;

	public override string Tooltip => !string.IsNullOrWhiteSpace(tooltip)
		? tooltip
		: ContentSamples.ItemsByType.TryGetValue(itemType, out var sample) ? sample.Name : Lang.GetItemNameValue(itemType);

	public override void Draw(SpriteBatch spriteBatch, Rectangle destinationRectangle, Color color, float baseScale)
	{
		var drawCenter = new Vector2(
			destinationRectangle.X + destinationRectangle.Width / 2,
			destinationRectangle.Y + destinationRectangle.Height / 2);

		AssetUtils.LoadVanillaItemTexture(itemType);
		var texture = TextureAssets.Item[itemType].Value;

		var frameRect = new Rectangle(0, 0, texture.Width, texture.Height);
		var origin = texture.Size() / 2;
		if (Main.itemAnimationsRegistered.Contains(itemType))
		{
			frameRect = Main.itemAnimations[itemType].GetFrame(texture);
			origin = new Vector2(frameRect.Width, frameRect.Height) / 2;
		}
		var scale = GetTextureScale(destinationRectangle, frameRect, baseScale);

		spriteBatch.Draw(texture, drawCenter, frameRect, color, 0, origin, scale, SpriteEffects.None, 0);
	}

	public static ItemQuestIcon Create(int itemType, string tooltip = null)
	{
		if ((uint)itemType >= TextureAssets.Item.Length)
		{
			throw new InvalidDataException();
		}

		return new ItemQuestIcon()
		{
			itemType = itemType,
			tooltip = tooltip ?? string.Empty,
		};
	}
}
