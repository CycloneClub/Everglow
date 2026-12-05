using Everglow.Commons.DataStructures;
using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.Presentation;
using Everglow.Commons.Mechanics.Quest.Presentation.Views;
using Everglow.Commons.UI.UIElements;
using Everglow.Commons.Utilities;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

public class UIQuestList : UIBlock
{
	private const int TransitionHalfDuration = 10;
	private UIContainerPanel _questList;
	private UIQuestListScrollbar _questScrollbar;
	private UIBlock _transitionInputBlock;
	private Action _pendingRefresh;
	private float _dissolveProgress = 1f;
	private Vector2 _dissolveNoiseOrigin = Vector2.zeroVector;
	private int _transitionDirection;

	public List<UIQuestItem> QuestItems => _questList.Elements.ConvertAll(x => x as UIQuestItem);

	public bool IsFilterTransitioning => _transitionDirection != 0;

	public override void OnInitialization()
	{
		Info.SetMargin(0);

		// Quest list
		_questList = new UIContainerPanel();
		Register(_questList);

		// Quest list scrollbar
		_questScrollbar = new UIQuestListScrollbar();
		_questScrollbar.Info.IsVisible = false;
		_questList.SetVerticalScrollbar(_questScrollbar);
		Register(_questScrollbar);

		_transitionInputBlock = new UIBlock
		{
			PanelColor = Color.Transparent,
			BorderWidth = 0,
		};
		_transitionInputBlock.Info.SetMargin(0);
		_transitionInputBlock.Info.Width.SetFull();
		_transitionInputBlock.Info.Height.SetFull();
		_transitionInputBlock.Info.IsSensitive = true;
		_transitionInputBlock.Info.InteractiveMask = true;
		_transitionInputBlock.Info.IsVisible = false;
		Register(_transitionInputBlock);
	}

	public override void Calculation()
	{
		_questScrollbar.Info.Top.SetValue(3, 0);
		_questScrollbar.Info.Width.SetValue(33);
		_questScrollbar.Info.Height.SetValue(PositionStyle.Full - (7, 0));
		_questScrollbar.Info.Left.SetValue(PositionStyle.Full - _questScrollbar.Info.Width);
		_questScrollbar.Info.IsVisible = QuestContainer.Instance.QuestListHasOverflow();
		base.Calculation();

		_questList.Info.Width.SetValue(PositionStyle.Full);
		_questList.Calculation();
		_questScrollbar.Calculation();
	}

	public bool HasOverflow()
	{
		bool hasOverflow = _questList.Elements.Any(element =>
		element.Info.Top.GetPixelBaseParent(_questList.Info.Size.Y)
		+ element.Info.Height.GetPixelBaseParent(_questList.Info.Size.Y) > _questList.Info.Size.Y);		
		return hasOverflow;
	}

	public override void Update(GameTime gt)
	{
		UpdateFilterTransition();
		base.Update(gt);

		if (_questList is not null && QuestContainer.Filter.IsFilterStable())
		{
			var hideList = QuestContainer.Filter.SpectrumBlockedAtInner || QuestContainer.Filter.SpectrumBlockedAtOuter;
			_questList.Info.IsHidden = hideList;
			_questList.Info.IsVisible = !hideList;
			PositionStyle top = (QuestContainer.Scale, 0f);
			foreach (var mI in _questList.Elements)
			{
				mI.OnInitialization();
				mI.Info.Top.SetValue(top);

				top += mI.Info.Height;
			}
		}
	}

	public override void Draw(SpriteBatch sb)
	{
		Texture2D background = Commons.ModAsset.Drop.Value;
		var newHitBox = HitBox;
		newHitBox.Y += 4;
		newHitBox.Height -= 8;
		newHitBox.X += 24;
		newHitBox.Width -= 60;
		_questScrollbar.Info.IsVisible = QuestContainer.Instance.QuestListHasOverflow();
		if (!_questScrollbar.Info.IsVisible)
		{
			newHitBox.Width += 33;
		}

		sb.Draw(background, newHitBox, new Rectangle(0, 0, 1, 1), Color.White * 0.5f);
		base.Draw(sb);
		// 上沿黑边标出列表区域，避免和上方筛选环混在一起。
		if (newHitBox.Width > 0 && newHitBox.Height > 0)
		{
			var topBorder = newHitBox;
			topBorder.Height = Math.Min(1, newHitBox.Height);
			topBorder.Y -= 1;
			sb.Draw(background, topBorder, new Rectangle(0, 0, 1, 1), Color.Black);
		}

		DrawDissolveMask(sb, newHitBox);
	}

	public void BeginFilterTransition(Action refreshAction)
	{
		ArgumentNullException.ThrowIfNull(refreshAction);
		_pendingRefresh = refreshAction;
		if (_transitionDirection == 0)
		{
			_dissolveNoiseOrigin = new Vector2(Main.rand.NextFloat(), Main.rand.NextFloat());
			_dissolveProgress = 1f;
			_transitionDirection = -1;
		}
		else if (_transitionDirection > 0)
		{
			_dissolveNoiseOrigin = new Vector2(Main.rand.NextFloat(), Main.rand.NextFloat());
			_transitionDirection = -1;
		}
		Info.InteractiveMask = true;
		_transitionInputBlock.Info.IsVisible = true;
	}

	public void QueueRefresh(Action refreshAction)
	{
		ArgumentNullException.ThrowIfNull(refreshAction);
		if (IsFilterTransitioning)
		{
			_pendingRefresh = refreshAction;
		}
		else
		{
			refreshAction();
		}
	}

	private void UpdateFilterTransition()
	{
		if (_transitionDirection < 0)
		{
			_dissolveProgress = Math.Max(0f, _dissolveProgress - 1f / TransitionHalfDuration);
			if (_dissolveProgress == 0f)
			{
				_pendingRefresh?.Invoke();
				_pendingRefresh = null;
				_transitionDirection = 1;
			}
		}
		else if (_transitionDirection > 0)
		{
			_dissolveProgress = Math.Min(1f, _dissolveProgress + 1f / TransitionHalfDuration);
			if (_dissolveProgress == 1f)
			{
				_transitionDirection = 0;
				Info.InteractiveMask = false;
				_transitionInputBlock.Info.IsVisible = false;
			}
		}
	}

	private void DrawDissolveMask(SpriteBatch sb, Rectangle maskBounds)
	{
		if (!IsFilterTransitioning || maskBounds.Width <= 0 || maskBounds.Height <= 0)
		{
			return;
		}

		Texture2D marble = ModAsset.Marble_Texture.Value;
		SpriteBatchState previousState = GraphicsUtils.GetState(sb).Value;
		Effect effect = ModAsset.QuestListDissolve.Value;
		effect.Parameters["uProgress"].SetValue(_dissolveProgress);
		effect.Parameters["uEdgeWidth"].SetValue(0.06f);
		effect.Parameters["uNoiseScale"].SetValue(new Vector2(0.5f));
		effect.Parameters["uNoiseOrigin"].SetValue(_dissolveNoiseOrigin);
		effect.Parameters["uNoise"].SetValue(ModAsset.Noise_Crack_Dense.Value);

		sb.End();
		sb.Begin(SpriteSortMode.Immediate, previousState.BlendState, SamplerState.PointWrap,
			previousState.DepthStencilState, previousState.RasterizerState, effect, previousState.TransformMatrix);
		effect.CurrentTechnique.Passes[0].Apply();
		maskBounds.Width += 40;
		maskBounds.Y -= 2;
		maskBounds.Height += 8;
		Rectangle coords = Info.HitBox;
		coords.X -= ParentElement.Info.HitBox.X;
		coords.Y -= ParentElement.Info.HitBox.Y;
		Rectangle source = new Rectangle(coords.X + 24, coords.Y + 4, maskBounds.Width, maskBounds.Height);
		sb.Draw(marble, maskBounds, source, Color.White);
		sb.End();
		sb.Begin(previousState);
	}

	/// <summary>
	/// 刷新任务列表
	/// </summary>
	public void RefreshList(QuestViewState? questState, QuestType? questType, QuestSourceBase questSource)
	{
		// 筛选任务状态，获得初始列表
		IEnumerable<QuestPresentationEntry> quests = QuestContainer.Service.GetAll();
		if (questState.HasValue)
		{
			quests = quests.Where(entry => entry.View.State == questState.Value);
		}

		// 筛选来源NPC
		quests = questSource is not null
			? quests.Where(entry => entry.View.Source == questSource || entry.View.SubSource == questSource)
			: quests.Where(entry => !(entry.View.State is QuestViewState.Available && entry.View.Source is not null && entry.View.Source != QuestSourceBase.Default));

		// 筛选任务类型
		if (questType.HasValue)
		{
			quests = quests.Where(entry => entry.View.Type == questType);
		}

		// 排序
		quests = quests.OrderBy(entry => entry.View, QuestViewComparer.Instance);

		// 生成任务UI元素
		List<BaseElement> elements = [];
		float ElementSpacing = 10 * QuestContainer.Scale;
		PositionStyle top = (4 * QuestContainer.Scale, 0f);
		foreach (QuestPresentationEntry entry in quests)
		{
			var element = new UIQuestItem(entry);
			element.OnInitialization();
			element.Info.Top.SetValue(top);
			element.Events.OnLeftDown += e =>
			{
				if (QuestContainer.Instance.SelectedItem != e)
				{
					QuestContainer.Instance.ChangeSelectedItem((UIQuestItem)e);
				}
			};

			elements.Add(element);

			top += element.Info.Height;
			top.Pixel += ElementSpacing;
		}
		_questList.ClearAllElements();
		_questList.AddElements(elements);
	}
}
