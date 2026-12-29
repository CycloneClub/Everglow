using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

internal class UIQuestListScrollbar : UIVerticalScrollbar
{
	public override float Scale => QuestContainer.Scale;

	internal QuestScrollThumb Thumb { get; private set; }

	public UIQuestListScrollbar()
	{
		Info.SetMargin(2);
	}

	public override void LoadEvents() =>
		Thumb ??= QuestScrollThumb.Attach(this, () => _waitToWheelValue, () => _wheelValue = _waitToWheelValue = 0f);

	protected override void DrawSelf(SpriteBatch sb)
	{
		Texture2D marble = ModAsset.Marble_Texture.Value;
		sb.Draw(marble, HitBox, new Rectangle(14, 233, 1, 1), Color.Black * 0.5f);

		var thumb = Info.HitBox;
		thumb.Y += Thumb.Offset;
		thumb.Height = Thumb.Length;

		// 纹理以滑块为原点，滚动时石纹随滑块一起移动。
		var source = new Rectangle(0, 0, thumb.Width, thumb.Height);
		sb.Draw(marble, thumb, source, Color.White);
	}
}
