using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements.QuestDetail;

public class UIQuestTextVerticalScrollbar : UIVerticalScrollbar
{
	public override float Scale => QuestContainer.Scale;

	internal QuestScrollThumb Thumb { get; private set; }

	private Rectangle ThumbBounds => new(HitBox.Center.X - (int)(11f * Scale), HitBox.Y + Thumb.Offset, (int)(22f * Scale), Thumb.Length);

	public override void LoadEvents() =>
		Thumb ??= QuestScrollThumb.Attach(this, () => _waitToWheelValue, () => _wheelValue = _waitToWheelValue = 0f);

	public UIQuestTextVerticalScrollbar()
	{
		Info.Width.SetValue(2f, 0f);
		_innerScale = new Vector2(22f, 50f);
		AlwaysOnLight = true;
	}

	public override bool ContainsPoint(Point point)
	{
		var track = HitBox;
		track.Inflate(10, 0);
		return track.Contains(point) || ThumbBounds.Contains(point);
	}

	protected override void DrawSelf(SpriteBatch sb)
	{
		var trackTexture = ModAsset.QuestSideRollingGroove.Value;
		sb.Draw(trackTexture, Info.TotalHitBox.Top() + new Vector2(0, -8), new Rectangle(0, 0, 7, 6), Color.White, 0, new Vector2(3.5f, 0), 2, SpriteEffects.None, 0);
		sb.Draw(trackTexture, new Rectangle(Info.TotalHitBox.Left - 6, Info.TotalHitBox.Top + 4, 14, Info.TotalHitBox.Height - 10), new Rectangle(0, 7, 7, 6), Color.White);
		sb.Draw(trackTexture, Info.TotalHitBox.Top() + new Vector2(0, Info.TotalHitBox.Height - 6), new Rectangle(0, 14, 7, 7), Color.White, 0, new Vector2(3.5f, 0), 2, SpriteEffects.None, 0);

		var thumbTexture = ModAsset.QuestSideRollingBlock.Value;
		var thumbFrame = new Rectangle(0, 0, 11, 25);
		if (Thumb.Dragging || ContainsPoint(Main.MouseScreen))
		{
			thumbFrame = new Rectangle(11, 0, 11, 25);
		}
		Thumb.Draw(sb, thumbTexture, ThumbBounds, thumbFrame);
	}
}
