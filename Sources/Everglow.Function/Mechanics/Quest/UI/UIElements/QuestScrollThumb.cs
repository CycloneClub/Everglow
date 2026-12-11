using Everglow.Commons.UI.UIElements;
using Terraria.GameInput;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

internal sealed class QuestScrollThumb
{
	private readonly BaseElement _bar;
	private readonly IScrollbar _scroll;
	private readonly bool _horizontal;
	private readonly Func<float> _target;
	private readonly Action _reset;
	private float _fraction = 1f;
	private int? _grabOffset;

	private int TrackLength => Math.Max(0, _horizontal ? _bar.HitBox.Width : _bar.HitBox.Height);

	private int MouseOffset => _horizontal ? Main.mouseX - _bar.HitBox.X : Main.mouseY - _bar.HitBox.Y;

	internal int Length => Math.Min(TrackLength, Math.Max(1, (int)MathF.Round(TrackLength * _fraction)));

	internal int Offset => (int)MathF.Round((TrackLength - Length) * _scroll.WheelValue);

	internal bool Dragging => _grabOffset.HasValue;

	internal static QuestScrollThumb Attach<T>(T bar, Func<float> target, Action reset, bool horizontal = false)
		where T : BaseElement, IScrollbar => new(bar, bar, target, reset, horizontal);

	private QuestScrollThumb(BaseElement bar, IScrollbar scroll, Func<float> target, Action reset, bool horizontal)
	{
		_bar = bar;
		_scroll = scroll;
		_target = target;
		_reset = reset;
		_horizontal = horizontal;
		bar.Events.OnLeftDown += _ =>
		{
			int offset = MouseOffset - Offset;
			_grabOffset = offset >= 0 && offset < Length ? offset : Length / 2;
		};
		bar.Events.OnLeftUp += _ => _grabOffset = null;
		bar.Events.OnUpdate += (_, _) =>
		{
			int travel = TrackLength - Length;
			if (_grabOffset is int grab && travel > 0)
			{
				scroll.WheelValue = (MouseOffset - grab) / (float)travel;
			}
		};
	}

	internal void SetView(float viewport, float content)
	{
		_fraction = content > 0f ? Math.Clamp(viewport / content, 0f, 1f) : 1f;
		_bar.Info.IsVisible = _fraction is > 0f and < 1f;
		if (!_bar.IsVisible)
		{
			_grabOffset = null;
			_reset();
		}
	}

	internal void Draw(SpriteBatch sb, Texture2D texture, Rectangle bounds, Rectangle frame)
	{
		int length = _horizontal ? bounds.Width : bounds.Height;
		int frameLength = _horizontal ? frame.Width : frame.Height;
		float scale = _horizontal ? (float)bounds.Height / frame.Height : (float)bounds.Width / frame.Width;
		if (length <= frameLength * scale)
		{
			sb.Draw(texture, bounds, frame, Color.White);
			return;
		}

		// Extend the central pixel strip so the marble border and gem tips retain their shape.
		int middle = frameLength / 2;
		int start = (int)MathF.Round(middle * scale);
		int end = (int)MathF.Round((frameLength - middle - 1) * scale);
		DrawSlice(0, middle, 0, start);
		DrawSlice(middle, 1, start, length - start - end);
		DrawSlice(middle + 1, frameLength - middle - 1, length - end, end);

		void DrawSlice(int sourceOffset, int sourceLength, int targetOffset, int targetLength)
		{
			Rectangle source = frame;
			Rectangle target = bounds;
			if (_horizontal)
			{
				source.X += sourceOffset;
				source.Width = sourceLength;
				target.X += targetOffset;
				target.Width = targetLength;
			}
			else
			{
				source.Y += sourceOffset;
				source.Height = sourceLength;
				target.Y += targetOffset;
				target.Height = targetLength;
			}
			sb.Draw(texture, target, source, Color.White);
		}
	}

	internal static void BindWheel(BaseElement region, Func<QuestScrollThumb> getThumb)
	{
		region.Info.IsSensitive = true;
		region.Events.OnMouseHover += _ =>
		{
			var thumb = getThumb();
			if (thumb is null || !thumb._bar.IsVisible)
			{
				return;
			}
			PlayerInput.LockVanillaMouseScroll("Everglow: Quest");
			thumb._scroll.WheelValue = thumb._target() - PlayerInput.ScrollWheelDeltaForUI / 1200f;
		};
	}
}
