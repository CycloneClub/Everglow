using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

internal class UIQuestListScrollbar : UIVerticalScrollbar
{
	public override float Scale => QuestContainer.Scale;

	internal QuestScrollThumb Thumb { get; private set; }

	private Rectangle ThumbBounds => new(HitBox.X, HitBox.Y + Thumb.Offset, HitBox.Width, Thumb.Length);

	public override void LoadEvents() =>
		Thumb ??= QuestScrollThumb.Attach(this, () => _waitToWheelValue, () => _wheelValue = _waitToWheelValue = 0f);

	public UIQuestListScrollbar()
	{
		AlwaysOnLight = true;
	}

	protected override void DrawSelf(SpriteBatch sb)
	{
		Texture2D marble = ModAsset.Marble_Texture.Value;
		sb.Draw(marble, HitBox, new Rectangle(14, 233, 1, 1), Color.Black * 0.5f);

		Rectangle thumb = ThumbBounds;
		Rectangle source = thumb;
		source.Offset(-ParentElement.ParentElement.HitBox.X, -ParentElement.ParentElement.HitBox.Y);
		sb.Draw(marble, thumb, source, Color.White);
		if (Thumb.Dragging || thumb.Contains(Main.MouseScreen.ToPoint()))
		{
			thumb.X += 1;
			Thumb.Draw(sb, ModAsset.QuestListThumb.Value, thumb, new Rectangle(38, 0, 36, 69));
		}
		else if (ContainsPoint(Main.MouseScreen.ToPoint()))
		{
			Texture2D highlight = ModAsset.QuestListThumb.Value;
			bool below = Main.MouseScreen.Y >= thumb.Center.Y;
			int edgeHeight = Math.Min(thumb.Height, Math.Max(1, (int)MathF.Round(4f * Scale)));
			var edge = new Rectangle(thumb.X + 1, below ? thumb.Bottom - edgeHeight : thumb.Top, thumb.Width, edgeHeight);
			sb.Draw(highlight, edge, new Rectangle(38, below ? 61 : 4, 36, 4), Color.White);
		}
	}
}
