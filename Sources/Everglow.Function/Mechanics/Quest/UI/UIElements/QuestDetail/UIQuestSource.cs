using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Everglow.Commons.UI.UIElements;
using static Everglow.Commons.Mechanics.Quest.UI.QuestContainer;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements.QuestDetail;

public class UIQuestSource : UIBlock
{
	private UIQuestCarousel carousel;
	private UIBlock prevBtn;
	private UIBlock nextBtn;
	private UIImage prevArrowIcon;
	private UIImage nextArrowIcon;
	private float layoutScale = 1f;

	private float ArrowIconWidth => 70f * Scale * layoutScale;

	public QuestIconGroup IconGroup { get; private set; }

	public UIQuestSource(QuestIconGroup iconGroup)
	{
		IconGroup = iconGroup;
	}

	public void SetIconGroup(QuestIconGroup iconGroup)
	{
		IconGroup = iconGroup;
		carousel.IconGroup = iconGroup;

		if (iconGroup != null && IconGroup.IconCount > 1)
		{
			prevBtn.Info.CanBeInteract = true;
			prevBtn.Info.IsHidden = false;
			prevBtn.Info.IsVisible = true;

			nextBtn.Info.CanBeInteract = true;
			nextBtn.Info.IsHidden = false;
			nextBtn.Info.IsVisible = true;
		}
		else
		{
			prevBtn.Info.CanBeInteract = false;
			prevBtn.Info.IsHidden = true;
			prevBtn.Info.IsVisible = false;

			nextBtn.Info.CanBeInteract = false;
			nextBtn.Info.IsHidden = true;
			nextBtn.Info.IsVisible = false;
		}
	}

	public override void OnInitialization()
	{
		base.OnInitialization();
		PanelColor = Color.Transparent;
		BorderColor = Color.Transparent;
		Info.SetMargin(0);
		Info.IsSensitive = true;

		carousel = new UIQuestCarousel();
		carousel.Info.HiddenOverflow = true;
		Register(carousel);

		prevBtn = new UIBlock();
		prevBtn.Info.CanBeInteract = true;
		prevBtn.Info.IsHidden = true;
		prevBtn.Info.IsVisible = false;
		prevBtn.Info.IsSensitive = true;
		prevBtn.PanelColor = Color.Transparent;
		prevBtn.BorderWidth = 0;
		prevBtn.Events.OnLeftDown += e =>
		{
			if (!IconGroup.IsFirstIcon)
			{
				IconGroup.Prev();
			}
		};
		Register(prevBtn);
		prevArrowIcon = new UIImage(ModAsset.QuestIconArrow.Value, Color.White);
		prevBtn.Register(prevArrowIcon);
		prevArrowIcon.SourceRectangle = new Rectangle(0, 0, 35, 25);
		prevArrowIcon.Color = Color.Gray;
		prevArrowIcon.Info.SetToCenter();

		nextBtn = new UIBlock();
		nextBtn.Info.CanBeInteract = true;
		nextBtn.Info.IsHidden = true;
		nextBtn.Info.IsVisible = false;
		nextBtn.Info.IsSensitive = true;
		nextBtn.PanelColor = Color.Transparent;
		nextBtn.BorderWidth = 0;
		nextBtn.Events.OnLeftDown += e =>
		{
			if (!IconGroup.IsLastIcon)
			{
				IconGroup.Next();
			}
		};
		Register(nextBtn);
		nextArrowIcon = new UIImage(ModAsset.QuestIconArrow.Value, Color.White);
		nextBtn.Register(nextArrowIcon);
		nextArrowIcon.SourceRectangle = new Rectangle(105, 0, 35, 25);
		nextArrowIcon.Info.SetToCenter();
		prevArrowIcon.Info.Width.SetValue(ArrowIconWidth);
		prevArrowIcon.Info.SetToCenter();
		nextArrowIcon.Info.Width.SetValue(ArrowIconWidth);
		nextArrowIcon.Info.SetToCenter();

		prevBtn.Events.OnMouseHover += e => PrevBtnMouseHover(prevArrowIcon, nextArrowIcon);
		prevBtn.Events.OnMouseOut += e => PrevBtnMouseOut(prevArrowIcon, nextArrowIcon);
		nextBtn.Events.OnMouseHover += e => NextBtnMouseHover(prevArrowIcon, nextArrowIcon);
		nextBtn.Events.OnMouseOut += e => NextBtnMouseOut(prevArrowIcon, nextArrowIcon);
	}

	public void PrevBtnMouseHover(UIImage prevIcon, UIImage nextIcon)
	{
		prevIcon.SourceRectangle = new Rectangle(0, 25, 35, 25);
		prevIcon.Color = Color.White;
		prevIcon.Info.Width.SetValue(ArrowIconWidth);
		prevIcon.Info.SetToCenter();
		if (IconGroup.IsFirstIcon)
		{
			prevIcon.SourceRectangle = new Rectangle(0, 0, 35, 25);
			prevIcon.Color = Color.Gray;
		}
		else
		{
			prevIcon.Info.Left.SetValue(nextIcon.Info.Left.Pixel - MathF.Sin((float)Main.timeForVisualEffects * 0.1f) * 10);
		}
		if (!IconGroup.IsLastIcon)
		{
			nextIcon.SourceRectangle = new Rectangle(105, 0, 35, 25);
			nextIcon.Color = Color.White * 0.75f;
		}
	}

	public void PrevBtnMouseOut(UIImage prevIcon, UIImage nextIcon)
	{
		prevIcon.SourceRectangle = new Rectangle(0, 0, 35, 25);
		prevIcon.Color = Color.White * 0.75f;
		if (IconGroup.IsFirstIcon)
		{
			prevIcon.Color = Color.Gray;
		}
		prevIcon.Info.Width.SetValue(ArrowIconWidth);
		prevIcon.Info.SetToCenter();
	}

	public void NextBtnMouseHover(UIImage prevIcon, UIImage nextIcon)
	{
		nextIcon.SourceRectangle = new Rectangle(105, 25, 35, 25);
		nextIcon.Color = Color.White;
		nextIcon.Info.Width.SetValue(ArrowIconWidth);
		nextIcon.Info.SetToCenter();
		if (IconGroup.IsLastIcon)
		{
			nextIcon.SourceRectangle = new Rectangle(105, 0, 35, 25);
			nextIcon.Color = Color.Gray;
		}
		else
		{
			nextIcon.Info.Left.SetValue(nextIcon.Info.Left.Pixel + MathF.Sin((float)Main.timeForVisualEffects * 0.1f) * 10);
		}
		if (!IconGroup.IsFirstIcon)
		{
			prevIcon.SourceRectangle = new Rectangle(0, 0, 35, 25);
			prevIcon.Color = Color.White * 0.75f;
		}
	}

	public void NextBtnMouseOut(UIImage prevIcon, UIImage nextIcon)
	{
		nextIcon.SourceRectangle = new Rectangle(105, 0, 35, 25);
		nextIcon.Color = Color.White * 0.75f;
		if (IconGroup.IsLastIcon)
		{
			nextIcon.Color = Color.Gray;
		}
		nextIcon.Info.Width.SetValue(ArrowIconWidth);
		nextIcon.Info.SetToCenter();
	}

	public override void Calculation()
	{
		base.Calculation();

		carousel.Info.Width.SetFull();
		carousel.Info.Height.SetFull();
		carousel.Info.SetToCenter();

		layoutScale = Math.Min(1f, Info.Width.Pixel / (480f * Scale));
		carousel.LayoutScale = layoutScale;
		float arrowOffset = Math.Max(0f, Info.Width.Pixel / (2f * Scale) - 70f * layoutScale);

		prevBtn.Info.Width.SetValue(70 * Scale * layoutScale);
		prevBtn.Info.Height.SetValue(50 * Scale * layoutScale);
		prevBtn.Info.Left.SetValue((-70 - arrowOffset) * Scale * layoutScale, 0.5f);
		prevBtn.Info.Top.SetValue(103 * Scale * layoutScale);

		nextBtn.Info.Width.SetValue(70 * Scale * layoutScale);
		nextBtn.Info.Height.SetValue(50 * Scale * layoutScale);
		nextBtn.Info.Left.SetValue(arrowOffset * Scale * layoutScale, 0.5f);
		nextBtn.Info.Top.SetValue(103 * Scale * layoutScale);
		prevArrowIcon.Info.Width.SetValue(ArrowIconWidth);
		prevArrowIcon.Info.SetToCenter();
		nextArrowIcon.Info.Width.SetValue(ArrowIconWidth);
		nextArrowIcon.Info.SetToCenter();
	}

	public class UIQuestCarousel : BaseElement
	{
		private const int Padding = 144;
		private const int MaxWidth = 128;
		private const int MinWidth = 64;

		private float globalMotionOffset = 0;

		private List<UIQuestSourceCarouselItem> iconUIElements;
		private QuestIconGroup iconGroup;

		public float LayoutScale { get; set; } = 1f;

		public QuestIconGroup IconGroup
		{
			get => iconGroup;
			set
			{
				iconGroup = value;

				ChildrenElements.Clear();
				if (iconGroup != null)
				{
					iconUIElements = iconGroup.Icons.Select(icon => new UIQuestSourceCarouselItem(icon)).ToList();
					foreach (var iE in iconUIElements)
					{
						Register(iE);
					}
				}
			}
		}

		public override void Update(GameTime gt)
		{
			base.Update(gt);

			if (IconGroup == null)
			{
				return;
			}

			// Update global offset moving to current icon
			float deltaTime = (float)gt.ElapsedGameTime.TotalSeconds;
			float targetOffset = -Padding * IconGroup.CurrentIndex;

			float lerpFactor = 1f - (float)Math.Pow(0.01f, deltaTime);
			globalMotionOffset = MathHelper.Lerp(globalMotionOffset, targetOffset, lerpFactor);

			if (Math.Abs(globalMotionOffset - targetOffset) < 0.5f)
			{
				globalMotionOffset = targetOffset;
			}

			for (int i = 0; i < iconUIElements.Count; i++)
			{
				var scale = QuestContainer.Scale * LayoutScale;
				var offsetX = (int)((Padding * i + globalMotionOffset) * scale);
				var offsetY = 0;

				var lerpValue = Math.Clamp(Math.Abs(offsetX) / (Padding * scale), 0, 1);
				var width = (int)MathHelper.Lerp((int)(MaxWidth * scale), (int)(MinWidth * scale), lerpValue);

				float drawColorV = (1 - lerpValue) * 0.6f + 0.4f;
				float alpha = (1 - lerpValue) * 0.7f + 0.3f;
				var drawColor = new Color(drawColorV, drawColorV, drawColorV, alpha);

				float bgCV = lerpValue * 0.04f + 0.2f;
				float bgA = (1 - lerpValue) * 0.7f + 0.3f;
				var bgC = new Color(bgCV, bgCV, bgCV, bgA);

				offsetX += HitBox.Width / 2 - width;
				offsetY += HitBox.Height / 2 - width;

				var icon = iconUIElements[i];
				icon.PanelColor = bgC;
				icon.BorderColor = Color.Gray;
				icon.Info.HiddenOverflow = true;
				icon.Info.Width.SetValue(width * 2);
				icon.Info.Height.SetValue(width * 2);
				icon.Info.Left.SetValue(offsetX);
				icon.Info.Top.SetValue(offsetY);
				icon.Color = drawColor;
				icon.Scale = width / (float)MaxWidth;
			}
		}

		public override void Draw(SpriteBatch sb)
		{
			if (iconGroup is not null && iconGroup.IconCount > 1)
			{
				Texture2D tex = ModAsset.QuestIconArrow.Value;
				int centerY = (int)Info.HitBox.Center().Y;
				sb.Draw(tex, new Rectangle(Info.HitBox.X, centerY - 1, Info.HitBox.Width, 2), new Rectangle(31, 12, 1, 1), Color.White);
			}
			base.Draw(sb);
		}

		protected override void DrawChildren(SpriteBatch sb)
		{
			if (IconGroup == null || IconGroup.IconCount == 0)
			{
				return;
			}

			int centerIndex = 0;
			float minValue = 1f;

			for (int i = 0; i < iconGroup.IconCount; i++)
			{
				var offsetX = Padding * i + globalMotionOffset;
				var value = Math.Clamp(Math.Abs(offsetX) / (Padding * 0.9f), 0, 1);
				if (value < minValue)
				{
					minValue = value;
					centerIndex = i;
				}
			}

			for (int i = 0; i < iconUIElements.Count; i++)
			{
				if (i != centerIndex)
				{
					iconUIElements[i].Draw(sb);
				}
			}

			iconUIElements[centerIndex].Draw(sb);
		}
	}

	public class UIQuestSourceCarouselItem : UIBlock
	{
		private readonly QuestIconBase _icon;

		public Color Color { get; set; } = Color.White;

		public float Scale { get; set; } = 1f;

		public UIQuestSourceCarouselItem(QuestIconBase icon)
		{
			_icon = icon;
			Events.OnMouseHover += Events_OnMouseHover;
		}

		private void Events_OnMouseHover(BaseElement baseElement)
		{
			QuestContainer.Instance.MouseText = _icon.Tooltip;
		}

		protected override void DrawSelf(SpriteBatch sb)
		{
			UIQuestBlock.DrawQuestPanel(sb, Info.TotalHitBox, Color.White * (PanelColor.A / 255f));
			int x = Info.TotalHitBox.X;
			int y = Info.TotalHitBox.Y;
			int w = Info.TotalHitBox.Width;
			int h = Info.TotalHitBox.Height;
			Texture2D tex_side = ModAsset.QuestTopicFrame_Bottom_Side.Value;
			sb.Draw(tex_side, new Rectangle(x + (w - 51) / 2, y + h - 7, 51, 7), null, Color.White * (PanelColor.A / 255f));
		}

		protected override void DrawChildren(SpriteBatch sb)
		{
			_icon.Draw(sb, HitBox, Color, Scale * 2.5f);
		}
	}
}
