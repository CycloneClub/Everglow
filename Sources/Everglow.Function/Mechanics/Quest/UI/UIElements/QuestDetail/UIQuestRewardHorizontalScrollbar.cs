using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements.QuestDetail;

public class UIQuestRewardHorizontalScrollbar : UIHorizontalScrollbar
{
	public override float Scale => QuestContainer.Scale;

	internal QuestScrollThumb Thumb { get; private set; }

	private Rectangle ThumbBounds => new(HitBox.X + Thumb.Offset, HitBox.Center.Y - (int)(11f * Scale), Thumb.Length, (int)(22f * Scale));

	public override void LoadEvents() =>
		Thumb ??= QuestScrollThumb.Attach(this, () => _waitToWheelValue, () => _wheelValue = _waitToWheelValue = 0f, horizontal: true);

	public UIQuestRewardHorizontalScrollbar()
	{
		Info.Width.SetValue(-28f, 1f);
		Info.Height.SetValue(20);
		Info.Left.SetValue(14f);
		Info.Top.SetValue(-60, 1f);
		AlwaysOnLight = true;
	}

	public override bool ContainsPoint(Point point) => base.ContainsPoint(point) || ThumbBounds.Contains(point);

	protected override void DrawSelf(SpriteBatch sb)
	{
		var trackTexture = ModAsset.QuestSideRollingGroove_H.Value;
		sb.Draw(trackTexture, Info.TotalHitBox.Left(), new Rectangle(0, 0, 6, 7), Color.White, 0, new Vector2(6f, 3.5f), 2, SpriteEffects.None, 0);
		int posY = (int)Info.TotalHitBox.Left().Y;
		int posX = Info.TotalHitBox.X;
		int width = Info.TotalHitBox.Width;
		sb.Draw(trackTexture, new Rectangle(posX, posY - 1, width, 2), new Rectangle(6, 3, 5, 1), Color.White);

		sb.Draw(trackTexture, Info.TotalHitBox.Right(), new Rectangle(11, 0, 6, 7), Color.White, 0, new Vector2(0f, 3.5f), 2, SpriteEffects.None, 0);

		var thumbTexture = ModAsset.QuestSideRollingBlock_H.Value;
		var thumbFrame = new Rectangle(0, 0, 29, 11);
		if (Thumb.Dragging || ContainsPoint(Main.MouseScreen))
		{
			thumbFrame = new Rectangle(0, 11, 29, 11);
		}
		Thumb.Draw(sb, thumbTexture, ThumbBounds, thumbFrame);
	}
}
