using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Everglow.Commons.Mechanics.Quest.Presentation.Views;
using Everglow.Commons.UI.UIElements;
using ReLogic.Graphics;
using Terraria.GameContent;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements.QuestDetail;

public class UIRewardsStripe : UIBlock
{
	private const int IconSize = 128;

	private const int ItemSpacing = 144;

	private UIQuestRewardHorizontalScrollbar _scrollBar;

	private IReadOnlyList<RewardView> rewards = [];

	public IReadOnlyList<RewardView> Rewards
	{
		get => rewards;
		set
		{
			rewards = value ?? [];
			Info.IsVisible = rewards.Count > 0;

			RemoveAll();
			_scrollBar = null;
			foreach (var reward in rewards)
			{
				var icon = new UIRewardsStripeItem(reward);
				icon.BorderColor = Color.Gray;
				icon.PanelColor = Color.White;
				icon.Info.HiddenOverflow = true;
				icon.Info.Width.SetValue(IconSize);
				icon.Info.Height.SetValue(IconSize);
				icon.Info.Top.SetValue(-IconSize / 2, 0.5f);
				Register(icon);
			}
			Calculation();
		}
	}

	public void SetRewards(IReadOnlyList<RewardView> rewards)
	{
		Rewards = rewards;
	}

	public override void OnInitialization()
	{
		base.OnInitialization();
		PanelColor = Color.Transparent;
		BorderColor = Color.Transparent;
		Info.SetMargin(0);
		Info.HiddenOverflow = true;
		Info.IsVisible = false;
		QuestScrollThumb.BindWheel(this, () => _scrollBar?.Thumb);
	}

	public override void Calculation()
	{
		base.Calculation();
		if (rewards.Count == 0)
		{
			return;
		}

		float contentWidth = ItemSpacing * (rewards.Count - 1) + IconSize;
		int viewportWidth = Info.HitBox.Width;
		float scrollRange = Math.Max(0f, contentWidth - viewportWidth);
		if (_scrollBar is null && viewportWidth > 0 && scrollRange > 0f)
		{
			_scrollBar = new UIQuestRewardHorizontalScrollbar();
			Register(_scrollBar);
		}
		_scrollBar?.Thumb.SetView(viewportWidth, contentWidth);

		float offset = scrollRange * (_scrollBar?.WheelValue ?? 0f);
		for (int i = 0; i < rewards.Count; i++)
		{
			var icon = ChildrenElements[i];
			float left = i * ItemSpacing - offset;
			if (icon.Info.Left.Pixel != left)
			{
				icon.Info.Left.SetValue(left);
				icon.Calculation();
			}
		}
	}
}

public class UIRewardsStripeItem : UIBlock
{
	public RewardView Reward { get; }

	public QuestIconBase Icon { get; }

	public Color Color { get; set; } = Color.White;

	public float Scale { get; set; } = 1f;

	public string MouseText => Icon.Tooltip;

	public UIRewardsStripeItem(RewardView reward)
	{
		ArgumentNullException.ThrowIfNull(reward);

		Reward = reward;
		Icon = Reward.Item is null
			? TextureQuestIcon.Create(ModAsset.Point.Value)
			: ItemQuestIcon.Create(Reward.Item.type);
		Events.OnMouseHover += Events_OnMouseHover;
	}

	private void Events_OnMouseHover(BaseElement baseElement)
	{
		QuestContainer.Instance.MouseText = MouseText;
		if (Reward.Item is not null)
		{
			Main.hoverItemName = Reward.Item.Name;
			Main.HoverItem = Reward.Item.Clone();
		}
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
		Icon.Draw(sb, HitBox, Color, Scale * 2.5f);

		if (Reward.Item is not null && Reward.Item.stack > 1)
		{
			string stack = Reward.Item.stack.ToString();
			var font = FontAssets.ItemStack.Value;
			var position = new Vector2(HitBox.Right - 8f, HitBox.Bottom - 8f);
			var origin = font.MeasureString(stack);
			sb.DrawString(font, stack, position, Color.White, 0f, origin, Scale, SpriteEffects.None, 0f);
		}
	}
}
