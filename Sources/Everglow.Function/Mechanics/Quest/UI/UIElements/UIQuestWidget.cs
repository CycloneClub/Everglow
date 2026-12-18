using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

public class UIQuestWidget : BaseElement
{
	private QuestSourceBase _source;
	private Vector2 _portraitSize;
	private readonly List<Rectangle> _portraitStrips = [];
	private Texture2D _hitTestFrame;
	private Color[] _framePixels;

	internal bool IsSubSource { get; init; }

	public override bool ContainsPoint(Point point)
	{
		if (!base.ContainsPoint(point))
		{
			return false;
		}

		if (!IsSubSource)
		{
			return true;
		}

		if (_source.SubSourceFrame is not { } frame)
		{
			float radius = HitBox.Width / 2f;
			return Vector2.DistanceSquared(point.ToVector2(), HitBox.Center()) <= radius * radius;
		}

		// 只在首次悬停时读取异形框，透明区域仍可命中下方的主来源。
		if (_hitTestFrame != frame)
		{
			_framePixels = new Color[frame.Width * frame.Height];
			frame.GetData(_framePixels);
			_hitTestFrame = frame;
		}
		var local = (point.ToVector2() + new Vector2(0.5f) - HitBox.Center()) / FrameScale(frame) + frame.Size() / 2f;
		var pixel = new Point((int)MathF.Floor(local.X), (int)MathF.Floor(local.Y));
		return frame.Bounds.Contains(pixel) && _framePixels[pixel.Y * frame.Width + pixel.X].A != 0;
	}

	public void SetSource(QuestSourceBase source)
	{
		_source = source;
		Info.IsVisible = source is not null;
	}

	public override void OnInitialization()
	{
		base.OnInitialization();
		Events.OnMouseHover += _ => QuestContainer.Instance.MouseText = _source.Name;
	}

	protected override void DrawSelf(SpriteBatch spriteBatch)
	{
		if (IsSubSource)
		{
			if (_source.SubSourceFrame is { } frame)
			{
				var icon = _source.Texture;
				float scale = FrameScale(frame);
				spriteBatch.Draw(frame, HitBox.Center(), null, Color.White, 0f, frame.Size() / 2f, scale, SpriteEffects.None, 0f);
				spriteBatch.Draw(icon, HitBox.Center(), null, Color.White, 0f, icon.Size() / 2f, scale, SpriteEffects.None, 0f);
			}
			else
			{
				DrawCircularSource(spriteBatch, _source.Texture);
			}
			return;
		}

		if (HitBox.Width >= 115)
		{
			UIQuestBlock.DrawQuestPanel(spriteBatch, HitBox, Color.White);
			var trim = new Rectangle(HitBox.Center.X - 25, HitBox.Bottom - 7, 51, 7);
			spriteBatch.Draw(ModAsset.QuestTopicFrame_Bottom_Side.Value, trim, Color.White);
		}

		Texture2D sourceTexture = _source.Texture;
		Vector2 sourceOrigin = sourceTexture.Size() / 2;
		float sourceScale = 0.9f * Math.Min(HitBox.Width / (float)sourceTexture.Width, HitBox.Height / (float)sourceTexture.Height);

		spriteBatch.Draw(sourceTexture, HitBox.Center(), null, Color.White, 0, sourceOrigin, sourceScale, SpriteEffects.None, 0);
	}

	private float FrameScale(Texture2D frame) => HitBox.Width / (float)Math.Max(frame.Width, frame.Height);

	private void DrawCircularSource(SpriteBatch spriteBatch, Texture2D portrait)
	{
		spriteBatch.Draw(ModAsset.QuestSubSourceFrame.Value, HitBox, Color.White);

		if (_portraitSize != portrait.Size())
		{
			_portraitSize = portrait.Size();
			BuildPortraitStrips();
		}

		Vector2 origin = _portraitSize / 2f;
		float radius = Math.Max(origin.X, origin.Y);
		float scale = HitBox.Width * 0.44f / radius;
		foreach (var strip in _portraitStrips)
		{
			spriteBatch.Draw(portrait, HitBox.Center(), strip, Color.White, 0f, origin - strip.TopLeft(), scale, SpriteEffects.None, 0f);
		}
	}

	// 圆内相邻等宽的行可合并绘制。裁切只取决于原图尺寸，与 UI 缩放无关。
	private void BuildPortraitStrips()
	{
		_portraitStrips.Clear();
		Vector2 origin = _portraitSize / 2f;
		float radius = Math.Max(origin.X, origin.Y);
		for (int y = 0; y < _portraitSize.Y; y++)
		{
			float dy = y + 0.5f - origin.Y;
			float halfWidth = MathF.Sqrt(radius * radius - dy * dy);
			int left = Math.Max(0, (int)MathF.Round(origin.X - halfWidth));
			if (_portraitStrips.Count > 0 && _portraitStrips[^1].X == left)
			{
				var strip = _portraitStrips[^1];
				strip.Height++;
				_portraitStrips[^1] = strip;
			}
			else
			{
				_portraitStrips.Add(new Rectangle(left, y, (int)_portraitSize.X - 2 * left, 1));
			}
		}
	}
}
