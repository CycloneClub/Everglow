using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

public class UIQuestWidget : BaseElement
{
	private QuestSourceBase _source;

	public void SetSource(QuestSourceBase source)
	{
		_source = source;
		Info.IsVisible = source is not null;
	}

	public override void OnInitialization()
	{
		base.OnInitialization();
		Events.OnMouseHover += _ =>
		{
			if (_source is not null)
			{
				QuestContainer.Instance.MouseText = _source.Name;
			}
		};
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		if (_source is null)
		{
			return;
		}

		Texture2D sourceTexture = _source.Texture;
		Vector2 sourceOrigin = sourceTexture.Size() / 2;
		float sourceScale = sourceTexture.Width >= sourceTexture.Height
			? HitBox.Width / (float)sourceTexture.Width
			: HitBox.Height / (float)sourceTexture.Height;

		spriteBatch.Draw(sourceTexture, HitBox.Center(), null, Color.White, 0, sourceOrigin, sourceScale, SpriteEffects.None, 0);
	}
}
