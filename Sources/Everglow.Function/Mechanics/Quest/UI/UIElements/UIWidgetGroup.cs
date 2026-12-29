using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Everglow.Commons.UI.UIElements;
using Everglow.Commons.Utilities;
using Terraria.GameContent.Bestiary;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

/// <summary>目标提示等大排列，仅在可用宽度不足时显示左右箭头。</summary>
public class UIWidgetGroup : BaseElement
{
	internal const int IconSize = 80;
	internal const int TrimOverhang = 6;

	private UIImage _previous;
	private UIImage _next;
	private readonly List<IconWidget> _icons = [];
	private int _firstVisible;

	public override void OnInitialization()
	{
		base.OnInitialization();
		Info.IsVisible = false;
		_previous = CreateArrow(0, -1);
		_next = CreateArrow(105, 1);
	}

	private UIImage CreateArrow(int x, int direction)
	{
		var arrow = new UIImage(ModAsset.QuestIconArrow.Value, Color.White)
		{
			SourceRectangle = new Rectangle(x, 0, 35, 25),
		};
		arrow.Events.OnLeftDown += _ => _firstVisible += direction;
		arrow.Events.OnMouseHover += _ => arrow.SourceRectangle = new Rectangle(x, 25, 35, 25);
		arrow.Events.OnMouseOut += _ => arrow.SourceRectangle = new Rectangle(x, 0, 35, 25);
		Register(arrow);
		return arrow;
	}

	public void SetIcons(IReadOnlyList<QuestIconBase> icons)
	{
		if (_icons.Count != icons.Count)
		{
			_firstVisible = 0;
		}
		Info.IsVisible = icons.Count > 0;
		while (_icons.Count > icons.Count)
		{
			Remove(_icons[^1]);
			_icons.RemoveAt(_icons.Count - 1);
		}
		for (int i = 0; i < icons.Count; i++)
		{
			if (i < _icons.Count)
			{
				_icons[i].SetIcon(icons[i]);
				continue;
			}

			var widget = new IconWidget(icons[i]);
			_icons.Add(widget);
			Register(widget);
		}
	}

	public override void Calculation()
	{
		if (!IsVisible)
		{
			return;
		}

		float width = Info.Width.Pixel;
		float size = Info.Height.Pixel;
		float gap = 8f * QuestContainer.Scale;
		bool overflow = _icons.Count * (size + gap) - gap > width;
		float arrowWidth = overflow ? Math.Min(35f * QuestContainer.Scale, width / 4f) : 0f;
		float available = width - 2f * arrowWidth;
		size = Math.Min(size, available);
		int count = Math.Clamp((int)((available + gap) / (size + gap)), 1, _icons.Count);
		_firstVisible = Math.Clamp(_firstVisible, 0, _icons.Count - count);

		LayoutArrow(_previous, 0f, _firstVisible > 0);
		LayoutArrow(_next, width - arrowWidth, _firstVisible + count < _icons.Count);
		float start = (width - count * (size + gap) + gap) / 2f;
		for (int i = 0; i < _icons.Count; i++)
		{
			var widget = _icons[i];
			int slot = i - _firstVisible;
			widget.Info.IsVisible = slot >= 0 && slot < count;
			widget.Info.Width.SetValue(size);
			widget.Info.Height.SetValue(size);
			widget.Info.Top.SetValue(-size / 2f, 0.5f);
			widget.Info.Left.SetValue(start + slot * (size + gap));
		}
		base.Calculation();

		void LayoutArrow(UIImage arrow, float left, bool enabled)
		{
			arrow.Info.IsVisible = overflow;
			arrow.Info.CanBeInteract = enabled;
			arrow.Color = enabled ? Color.White : Color.Gray;
			arrow.Info.Width.SetValue(arrowWidth);
			arrow.Info.Height.SetValue(arrowWidth * 25f / 35f);
			arrow.Info.Left.SetValue(left);
			arrow.Info.Top.SetValue(-arrow.Info.Height.Pixel / 2f, 0.5f);
		}
	}

	private sealed class IconWidget : BaseElement
	{
		private QuestIconBase _icon;
		private NPCPreview _preview;

		public IconWidget(QuestIconBase icon)
		{
			SetIcon(icon);
			Info.HiddenOverflow = true;
			Events.OnMouseHover += _ => QuestContainer.Instance.MouseText = _icon.Tooltip;
		}

		public void SetIcon(QuestIconBase icon)
		{
			_icon = icon;
			if (icon is not NPCQuestIcon npc)
			{
				_preview = null;
			}
			else if (_preview?.Type != npc.NPCType)
			{
				_preview = new NPCPreview(npc.NPCType);
			}
		}

		public override Rectangle TransformedHiddenOverflowRectangle
		{
			get
			{
				// 裁切只跟随正方形框体，不包含框下的装饰。
				var topLeft = Vector2.Transform(HitBox.TopLeft(), Main.UIScaleMatrix);
				var bottomRight = Vector2.Transform(HitBox.BottomRight(), Main.UIScaleMatrix);
				int left = PixelEdge(topLeft.X);
				int top = PixelEdge(topLeft.Y);
				return new Rectangle(left, top, PixelEdge(bottomRight.X) - left, PixelEdge(bottomRight.Y) - top);

				static int PixelEdge(float value) => (int)MathF.Ceiling(value - 0.5f);
			}
		}

		public override void Draw(SpriteBatch sb)
		{
			base.Draw(sb);

			// 原框第 73 行起已含宝石。上下沿共用顶部金边，中段只取两侧和内金线。
			var frame = ModAsset.QuestObjectiveIcon_Frame.Value;
			var rim = new Rectangle(0, 0, IconSize, 3);
			float scale = HitBox.Width / (float)IconSize;
			int edge = (int)MathF.Round(rim.Height * scale);
			var top = new Rectangle(HitBox.X, HitBox.Y, HitBox.Width, edge);
			var middle = new Rectangle(HitBox.X, top.Bottom, HitBox.Width, HitBox.Height - 2 * edge);
			var bottom = new Rectangle(HitBox.X, middle.Bottom, HitBox.Width, edge);
			sb.Draw(frame, top, rim, Color.White);
			sb.Draw(frame, middle, new Rectangle(0, 5, IconSize, 64), Color.White);
			sb.Draw(frame, bottom, rim, Color.White, 0f, Vector2.Zero, SpriteEffects.FlipVertically, 0f);

			// 装饰首行压住框底，余下六行在框外，不占用图标视口。
			var trim = ModAsset.QuestTopicFrame_Bottom_Side.Value;
			int width = (int)MathF.Round(trim.Width * scale);
			int height = (int)MathF.Round(trim.Height * scale);
			int y = HitBox.Bottom + (int)MathF.Round(TrimOverhang * scale) - height;
			sb.Draw(trim, new Rectangle(HitBox.X + (HitBox.Width - width) / 2, y, width, height), Color.White);
		}

		protected override void DrawChildren(SpriteBatch sb)
		{
			sb.Draw(ModAsset.QuestObjectiveIcon_Background.Value, HitBox, new Rectangle(5, 7, 70, 60), Color.White);
			var content = HitBox;
			if (_preview is null)
			{
				int padding = content.Width / 10;
				content.Inflate(-padding, -padding);
			}
			else if (_preview.TryDraw(sb, content))
			{
				return;
			}

			_icon.Draw(sb, content);
		}
	}

	// 动画状态只属于当前可见提示的槽位，任务视图只提供 NPC 类型和提示文字。
	private sealed class NPCPreview(int type)
	{
		// 原版图鉴按钮宽高 72，四边各留 2 像素。
		private const int BestiaryIconSize = 68;
		private IEntryIcon _entryIcon;
		private bool _iconResolved;
		private uint? _lastUpdateTick;

		public int Type { get; } = type;

		public bool TryDraw(SpriteBatch spriteBatch, Rectangle destination)
		{
			if (!_iconResolved && Main.BestiaryDB is { } database)
			{
				bool hidden = NPCID.Sets.NPCBestiaryDrawOffset.TryGetValue(Type, out var modifiers) && modifiers.Hide;
				if (!hidden && database.FindEntryByNPCID(Type).Icon is { } icon)
				{
					AssetUtils.LoadVanillaNPCTexture(Type);
					_entryIcon = icon.CreateClone();
				}
				_iconResolved = true;
			}

			if (_entryIcon is null)
			{
				return false;
			}

			var settings = new EntryIconDrawSettings
			{
				iconbox = new Rectangle(0, 0, BestiaryIconSize, BestiaryIconSize),
				IsHovered = true,
				IsPortrait = false,
			};
			// 同一帧可能多次绘制 UI。只更新一次，每次都按当前区域绘制。
			uint tick = Main.GameUpdateCount;
			if (_lastUpdateTick != tick)
			{
				_entryIcon.Update(default, settings.iconbox, settings);
				_lastUpdateTick = tick;
			}

			// 整体映射图鉴视口，保留 NPC 自身的偏移、缩放以及外层 UI 的变换和裁切。
			float scale = destination.Width / (float)BestiaryIconSize;
			var state = spriteBatch.GetState().Value;
			var iconState = state with
			{
				SortMode = SpriteSortMode.Immediate,
				TransformMatrix = Matrix.CreateScale(scale, scale, 1f) * Matrix.CreateTranslation(destination.X, destination.Y, 0f) * state.TransformMatrix,
			};
			using var scope = iconState.BeginScope(spriteBatch);
			_entryIcon.Draw(default, spriteBatch, settings);
			return true;
		}
	}
}
