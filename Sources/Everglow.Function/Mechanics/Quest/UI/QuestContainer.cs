using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.Presentation;
using Everglow.Commons.Mechanics.Quest.Presentation.Views;
using Everglow.Commons.Mechanics.Quest.UI.UIElements;
using Everglow.Commons.Mechanics.Quest.UI.UIElements.QuestDetail;
using Everglow.Commons.UI;
using Everglow.Commons.UI.UIElements;
using Microsoft.CodeAnalysis;
using ReLogic.Graphics;
using Terraria.GameContent;

namespace Everglow.Commons.Mechanics.Quest.UI;

public class QuestContainer : UIContainerElement
{
	public static QuestContainer Instance => (QuestContainer)UISystem.EverglowUISystem.Elements[typeof(QuestContainer).FullName];

	public static UIQuestDetailSubContent DetailSub => Instance._questDetailSubContent;

	public static UIQuestDetailTipContent DetailTip => Instance._questDetailTip;

	public static UIQuestFilter Filter => Instance._questFilter;

	public static QuestPresentationService Service => ModContent.GetInstance<QuestPresentationSystem>().Service;

	/// <summary>
	/// Scale factor for all UI elements in the quest system
	/// </summary>
	public static float Scale => Instance.ResolutionFactor;

	public int CurrentPanelWidth = 1840;

	public int CurrentPanelHeight = 1024;

	public int LeftPartOffsetWidth = 0;

	// ==================== UI elements ==================== //
	private UIBlock _panel;
	private UIQuestBackground _panelBackground;

	// private UIBlock _panelCoverContainer;
	// private UIImage _panelCover;
	private UIQuestDetail _questDetail;
	private UIQuestHint _questHint;
	private UIQuestDetailSubContent _questDetailSubContent;
	private UIQuestDetailTipContent _questDetailTip;

	private UIQuestList _questList;
	private UIQuestFilter _questFilter;
	private QuestSourceBase _sourceFilter;

	private UIImage _maximize;
	private UIImage _close;
	private UIBlock _containerMiddle;
	private bool _isMaximized;
	private bool _isDraggingMiddle;
	private bool _isMouseOverMiddle;
	private float _middleDragStartX;
	private int _restorePanelWidth;
	private int _restorePanelHeight;
	private int _oldLeftPartOffsetWidth;
	private BaseElement.PositionStyle _restorePanelLeft;
	private BaseElement.PositionStyle _restorePanelTop;

	// ==================== Private data fields ==================== //
	private float resolutionFactor = 1;

	/// <summary>
	/// The factor used to scale the UI elements inside the quest system.
	/// </summary>
	public float ResolutionFactor
	{
		get => resolutionFactor;
		private set
		{
			resolutionFactor = Math.Max(value, 0.5f);
		}
	}

	/// <summary>
	/// Mouse text for tooltip
	/// </summary>
	public string MouseText { get; set; } = string.Empty;

	private QuestIdentity? _selectedQuest;
	private int _entryRefreshTimer;

	/// <summary>
	/// UI instance of the selected quest.
	/// <para/>Use <see cref="ChangeSelectedItem(UIQuestItem)"/> to change this value.
	/// <para/>If <c>null</c>, no quest item is selected.
	/// </summary>
	public UIQuestItem SelectedItem => _selectedQuest is QuestIdentity identity
		? _questList?.QuestItems.FirstOrDefault(item => item.View.Identity == identity)
		: null;

	public QuestContainer()
	{
		Player.Hooks.OnEnterWorld += OnEnterWorld;
		Main.OnResolutionChanged += OnResolutionChanged_Adapt;
	}

	public void SubscribePresentationEvents(QuestPresentationSystem presentationSystem)
	{
		presentationSystem.QuestAdded += _ => RefreshQuestContainer();
		presentationSystem.QuestRemoved += _ => RefreshQuestContainer();
		presentationSystem.QuestStatusUpdated += _ => RefreshQuestContainer();
		presentationSystem.QuestObjectiveUpdated += OnQuestObjectiveUpdated;
	}

	public void Unload()
	{
		Player.Hooks.OnEnterWorld -= OnEnterWorld;
		Main.OnResolutionChanged -= OnResolutionChanged_Adapt;
	}

	/// <summary>
	/// Close quest panel on enter world
	/// </summary>
	/// <param name="player"></param>
	private void OnEnterWorld(Player player)
	{
		if (player.whoAmI == Main.myPlayer)
		{
			Close();
			RefreshQuestContainer();
			_panel.Info.SetToCenter();
		}
	}

	/// <summary>
	/// Update resolution factor and refresh ui on resolution changed
	/// </summary>
	/// <param name="resolution"></param>
	private void OnResolutionChanged_Adapt(Vector2 resolution)
	{
		_panel.Info.SetToCenter();
	}

	private void RefreshQuestContainer()
	{
		if (!Main.gameMenu)
		{
			RefreshList();
		}
	}

	public override void OnInitialization()
	{
		base.OnInitialization();

		_panel = new UIBlock();
		_panel.PanelColor = Color.Transparent;
		_panel.CanDrag = true;
		_panel.CanLeftResize = true;
		_panel.CanRightResize = true;
		_panel.CanTopResize = true;
		_panel.CanBottomResize = true;
		_panel.MinWidthPixel = 1200;
		_panel.MinHeightPixel = 640;
		_panel.Info.Width.SetValue(2048);
		_panel.Info.Height.SetValue(1440);
		_panel.Info.SetToCenter();
		Register(_panel);

		// Background image
		_panelBackground = new UIQuestBackground();
		_panelBackground.Info.HiddenOverflow = true;
		_panelBackground.Info.SetMargin(0);
		_panelBackground.Info.CanBeInteract = false;
		_panelBackground.ShowBorder = (false, false, false, false);
		_panel.Register(_panelBackground);

		// Quest filter
		_questFilter = new UIQuestFilter();
		_panel.Register(_questFilter);

		// Quest details
		_questDetail = new UIQuestDetail();
		_questDetail.PanelColor = Color.Transparent;
		_questDetail.BorderWidth = 0;
		_panel.Register(_questDetail);

		// Persistent hint content shares the detail bounds and replaces its whole subtree.
		_questHint = new UIQuestHint();
		_panel.Register(_questHint);

		// Quest detail mask
		_questDetailSubContent = new UIQuestDetailSubContent();
		_questDetailSubContent.BorderWidth = 0;
		_questDetailSubContent.Info.InteractiveMask = true;
		_questDetailSubContent.Info.IsVisible = false;
		_panel.Register(_questDetailSubContent);

		// Quest detail tip
		_questDetailTip = new UIQuestDetailTipContent();
		_questDetailTip.BorderWidth = 0;
		_questDetailTip.Info.InteractiveMask = true;
		_questDetailTip.Info.IsVisible = false;
		_panel.Register(_questDetailTip);

		// Quest list
		_questList = new UIQuestList();
		_questList.PanelColor = Color.Transparent;
		_questList.BorderWidth = 0;
		_panel.Register(_questList);

		// Window controls
		_maximize = new UIImage(ModAsset.QuestBoard_Maximize.Value, Color.White);
		ConfigureWindowButton(_maximize, TogglePanelSize, () => QuestText.Get(_isMaximized ? "UI.Restore" : "UI.Maximize"), () =>
		{
			_maximize.SourceRectangle = new Rectangle(_isMaximized ? 0 : 80, 32, 80, 32);
		}, () =>
		{
			_maximize.SourceRectangle = new Rectangle(_isMaximized ? 0 : 80, 32, 80, 32);
		}, () =>
		{
			_maximize.SourceRectangle = new Rectangle(_isMaximized ? 0 : 80, 0, 80, 32);
		});
		_maximize.Info.Width.SetValue(80);
		_maximize.Info.Height.SetValue(32);
		_maximize.SourceRectangle = new Rectangle(0, 0, 80, 32);
		_panel.Register(_maximize);

		_close = new UIImage(ModAsset.QuestBoard_Close.Value, Color.White);
		ConfigureWindowButton(_close, () => Close(), () => QuestText.Get("UI.Close"), () => _close.SourceRectangle = new Rectangle(0, 32, 80, 32), () => _close.SourceRectangle = new Rectangle(0, 32, 80, 32), () => _close.SourceRectangle = new Rectangle(0, 0, 80, 32));
		_close.Info.Width.SetValue(80);
		_close.Info.Height.SetValue(32);
		_close.SourceRectangle = new Rectangle(0, 0, 80, 32);
		_panel.Register(_close);

		_containerMiddle = new UIBlock();
		_containerMiddle.PanelColor = Color.Transparent;
		_containerMiddle.BorderWidth = 0;
		_containerMiddle.Info.Left.SetValue(690);
		_containerMiddle.Info.Top.SetValue(0);
		_containerMiddle.Info.Width.SetValue(50);
		_containerMiddle.Info.Height.SetValue(0, 1);
		_containerMiddle.Events.OnLeftDown += _ =>
		{
			_isDraggingMiddle = true;
			_middleDragStartX = Main.MouseScreen.X;
			_oldLeftPartOffsetWidth = LeftPartOffsetWidth;
		};
		_containerMiddle.Events.OnLeftUp += _ =>
		{
			_isDraggingMiddle = false;
		};
		_containerMiddle.Events.OnMouseHover += _ =>
		{
			_isMouseOverMiddle = true;
		};
		_containerMiddle.Events.OnMouseOut += _ =>
		{
			_isMouseOverMiddle = false;
		};
		_panel.Register(_containerMiddle);
	}

	private void ConfigureWindowButton(UIImage button, Action onClick, Func<string> tooltip, Action onMouseHover = default, Action onMouseOver = default, Action onMouseOut = default)
	{
		button.Info.IsSensitive = true;
		button.Info.SetMargin(0);
		button.Events.OnLeftDown += _ => onClick();
		button.Events.OnMouseHover += _ =>
		{
			MouseText = tooltip();
			onMouseHover.Invoke();
		};
		button.Events.OnMouseOver += _ =>
		{
			onMouseOver.Invoke();
		};
		button.Events.OnMouseOut += _ =>
		{
			MouseText = string.Empty;
			button.Color = Color.White;
			onMouseOut.Invoke();
		};
	}

	private void TogglePanelSize()
	{
		if (_isMaximized)
		{
			_isMaximized = false;
			CurrentPanelWidth = _restorePanelWidth;
			CurrentPanelHeight = _restorePanelHeight;
			_panel.Info.Width.SetValue(_restorePanelWidth, 0);
			_panel.Info.Height.SetValue(_restorePanelHeight, 0);
			_panel.Info.Left.SetValue(_restorePanelLeft);
			_panel.Info.Top.SetValue(_restorePanelTop);
		}
		else
		{
			_restorePanelWidth = CurrentPanelWidth;
			_restorePanelHeight = CurrentPanelHeight;
			_restorePanelLeft = _panel.Info.Left;
			_restorePanelTop = _panel.Info.Top;
			_isMaximized = true;
		}

		Calculation();
	}

	public override void Calculation()
	{
		base.Calculation();
		bool shouldSetToCenter = false;
		if (_isMaximized)
		{
			CurrentPanelWidth = Main.screenWidth;
			CurrentPanelHeight = Main.screenHeight;
		}
		else if (CurrentPanelWidth > Main.screenWidth)
		{
			_panel.Info.Width.SetValue(Main.screenWidth, 0);
			shouldSetToCenter = true;
		}
		if (!_isMaximized && CurrentPanelHeight > Main.screenHeight)
		{
			_panel.Info.Height.SetValue(Main.screenHeight, 0);
			shouldSetToCenter = true;
		}
		if (!_isMaximized && _panel.Info.Width.Pixel > 0 && _panel.Info.Height.Pixel > 0)
		{
			CurrentPanelWidth = (int)_panel.Info.Width.Pixel;
			CurrentPanelHeight = (int)_panel.Info.Height.Pixel;
			if (CurrentPanelWidth < _panel.MinWidthPixel)
			{
				CurrentPanelWidth = _panel.MinWidthPixel;
				shouldSetToCenter = true;
			}
			if (CurrentPanelHeight < _panel.MinHeightPixel)
			{
				CurrentPanelHeight = _panel.MinHeightPixel;
				shouldSetToCenter = true;
			}
		}
		float width = CurrentPanelWidth;
		float height = CurrentPanelHeight;

		_panel.Info.Width.SetValue(width, 0f);
		_panel.Info.Height.SetValue(height, 0f);
		if (shouldSetToCenter)
		{
			_panel.Info.SetToCenter();
		}
		if (_isMaximized)
		{
			_panel.Info.Left.SetValue(-Main.screenWidth * 0.5f);
			_panel.Info.Top.SetValue(-Main.screenHeight * 0.5f);
		}
		_panel.CanDrag = !_isMaximized;
		_panelBackground.Info.Width.SetFull();
		_panelBackground.Info.Height.SetFull();

		int widthBeginSquzze = 1500;
		int originalLeftPartWidth = 740;
		float leftPartWidth = originalLeftPartWidth + LeftPartOffsetWidth;
		if (width < widthBeginSquzze)
		{
			leftPartWidth -= widthBeginSquzze - width;
			originalLeftPartWidth -= (int)(widthBeginSquzze - width);
		}
		if (leftPartWidth < 420)
		{
			LeftPartOffsetWidth += 420 - (int)leftPartWidth;
			leftPartWidth = originalLeftPartWidth + LeftPartOffsetWidth;
		}

		float detailWidth = width - (leftPartWidth + 20);
		_questDetail.Info.Left.SetValue(leftPartWidth - 40, 0);
		_questDetail.Info.Top.SetValue(60);
		_questDetail.Info.Width.SetValue(detailWidth);
		_questDetail.Info.Height.SetValue(height - 120);

		_questHint.Info.Left.SetValue(leftPartWidth - 40, 0);
		_questHint.Info.Top.SetValue(60);
		_questHint.Info.Width.SetValue(detailWidth);
		_questHint.Info.Height.SetValue(height - 120);

		_questDetailSubContent.Info.Left.SetValue(leftPartWidth, 0);
		_questDetailSubContent.Info.Top.SetValue(60);
		_questDetailSubContent.Info.Width.SetValue(detailWidth);
		_questDetailSubContent.Info.Height.SetValue(height - 120);

		_questDetailTip.Info.Left.SetValue(leftPartWidth, 0);
		_questDetailTip.Info.Top.SetValue(60);
		_questDetailTip.Info.Width.SetValue(detailWidth);
		_questDetailTip.Info.Height.SetValue(height - 120);

		float questListWidth = leftPartWidth - 130;
		bool questList_hasOverflow = _questList.QuestItems.Any(element =>
			element.Info.Top.GetPixelBaseParent(_questList.Info.Size.Y)
				+ element.Info.Height.GetPixelBaseParent(_questList.Info.Size.Y) > _questList.Info.Size.Y);
		// if (!questList_hasOverflow)
		// {
		// questListWidth += 33;
		// }

		_questList.Info.Top.SetValue(414f * ResolutionFactor, 0);
		_questList.Info.Left.SetValue(40f * ResolutionFactor, 0);
		_questList.Info.Width.SetValue(questListWidth, 0f);
		_questList.Info.Height.SetValue(height - 470 * ResolutionFactor, 0f);

		_questFilter.Info.Top.SetValue(35);
		_questFilter.Info.Left.SetValue(leftPartWidth * 0.5f - 350 * 0.5f);
		_questFilter.Info.Width.SetValue(350);
		_questFilter.Info.Height.SetValue(350);

		float windowButtonWidth = 80 * ResolutionFactor;
		float windowButtonHeight = 32 * ResolutionFactor;
		_maximize.Info.Width.SetValue(windowButtonWidth);
		_maximize.Info.Height.SetValue(windowButtonHeight);
		_maximize.Info.Left.SetValue(-2 * windowButtonWidth, 1);
		_maximize.Info.Top.SetValue(0);
		if (_maximize.SourceRectangle is not null)
		{
			_maximize.SourceRectangle = new Rectangle(_isMaximized ? 0 : 80, _maximize.SourceRectangle.Value.Y, _maximize.SourceRectangle.Value.Width, _maximize.SourceRectangle.Value.Height);
		}

		_close.Info.Width.SetValue(windowButtonWidth);
		_close.Info.Height.SetValue(windowButtonHeight);
		_close.Info.Left.SetValue(-windowButtonWidth, 1);
		_close.Info.Top.SetValue(0);
		_close.Color = Color.White;
		_containerMiddle.Info.Left.SetValue(_questList.Info.Left.Pixel + questListWidth, 0);
		_containerMiddle.Info.Top.SetValue(58);
		_containerMiddle.Info.Height.SetValue(-112, 1);
		_containerMiddle.Info.Width.SetValue(50);
		if (_isDraggingMiddle)
		{
			LeftPartOffsetWidth = (int)(Main.MouseScreen.X - _middleDragStartX) + _oldLeftPartOffsetWidth;
		}
		LeftPartOffsetWidth = Math.Clamp(LeftPartOffsetWidth, -originalLeftPartWidth + 420, (int)_panel.Info.Width.Pixel - 450 - originalLeftPartWidth);
	}

	public bool QuestListHasOverflow()
	{
		bool questList_hasOverflow = _questList.QuestItems.Any(element =>
					element.Info.Top.GetPixelBaseParent(_questList.Info.Size.Y)
						+ element.Info.Height.GetPixelBaseParent(_questList.Info.Size.Y) > _questList.Info.Size.Y);
		return questList_hasOverflow;
	}

	public override void Update(GameTime gt)
	{
		if (Main.playerInventory)
		{
			Close();
			return;
		}

		// Available/Locked quests do not emit the periodic active-objective events.
		if (++_entryRefreshTimer >= 20)
		{
			_entryRefreshTimer = 0;
			RefreshEntries();
		}
		base.Update(gt);
		Calculation();
	}

	private void RefreshEntries()
	{
		if (Service is null)
		{
			return;
		}

		var entries = Service.GetAll().ToDictionary(entry => entry.View.Identity);
		foreach (UIQuestItem item in _questList.QuestItems)
		{
			if (!entries.TryGetValue(item.View.Identity, out QuestPresentationEntry entry)
				|| item.View.State != entry.View.State
				|| item.View.Type != entry.View.Type
				|| item.View.Source != entry.View.Source
				|| item.View.SubSource != entry.View.SubSource)
			{
				RefreshList();
				return;
			}
			UpdateEntry(item, entry);
		}
	}

	/// <summary>
	/// 打开任务面板
	/// 该方法用于显示任务面板，并根据传入的参数设置 NPC 模式和 NPC 来源。
	/// <para/>打开全局任务面板：无需参数
	/// <para/>打开NPC任务面板：
	/// 1. nPCMode (bool): 表示是否启用 NPC 模式。
	/// 2. nPCSource (int): 表示来源 NPC 的 ID。
	/// </summary>
	/// <param name="args"></param>
	/// <exception cref="ArgumentException">
	/// 如果参数类型不正确，抛出此异常。
	/// </exception>
	public override void Show(params object[] args)
	{
		if (Main.playerInventory)
		{
			Close();
			return;
		}

		// Open quest panel in different mode based on the arguments.
		if (args.Length == 1) // Open NPC quest panel
		{
			// Take the first argument as the NPC mode.
			if (args[0] is QuestSourceBase source)
			{
				// Set NPC mode and source NPC.
				_sourceFilter = source;
			}
			else
			{
				// Throw an exception if the argument type is incorrect.
				throw new ArgumentException("Invalid argument types. Expected: nPCMode (bool) and nPCSource (int).");
			}
		}
		else // Open global quest panel
		{
			_sourceFilter = null;
		}

		RefreshQuestContainer();
		_entryRefreshTimer = 0;

		// Display the quest panel.
		base.Show(args);
	}

	/// <summary>
	/// 打开任务面板，同时选中指定任务
	/// </summary>
	/// <param name="questName"></param>
	public void ShowWithQuest(string questName)
	{
		Show();
		if (!IsVisible)
		{
			return;
		}

		foreach (var questItem in _questList.QuestItems)
		{
			if (questItem.View.Identity.DefinitionId == questName)
			{
				ChangeSelectedItem(questItem);
				return;
			}
		}
	}

	/// <summary>
	/// 刷新任务列表
	/// </summary>
	public void RefreshList(bool animateFilterChange = false)
	{
		QuestIdentity? selectedQuest = _selectedQuest;
		Action refresh = () => RefreshListImmediately(selectedQuest);
		if (animateFilterChange)
		{
			_questList.BeginFilterTransition(refresh);
		}
		else
		{
			_questList.QueueRefresh(refresh);
		}
	}

	private void RefreshListImmediately(QuestIdentity? selectedQuest)
	{
		_questList.RefreshList(_questFilter.QuestStateValue, _questFilter.QuestTypeValue, _sourceFilter);

		if (selectedQuest is QuestIdentity identity)
		{
			UIQuestItem selectedItem = _questList.QuestItems.FirstOrDefault(item => item.View.Identity == identity);
			ChangeSelectedItem(selectedItem);
		}
		else
		{
			ChangeSelectedItem(null);
		}
	}

	private void OnQuestObjectiveUpdated(QuestIdentity identity)
	{
		UIQuestItem item = _questList.QuestItems.FirstOrDefault(item => item.View.Identity == identity);
		if (item is null
			|| !Service.TryGet(identity, out QuestPresentationEntry entry))
		{
			return;
		}

		UpdateEntry(item, entry);
	}

	private void UpdateEntry(UIQuestItem item, QuestPresentationEntry entry)
	{
		QuestView previous = item.View;
		item.UpdateEntry(entry);
		if (SelectedItem != item)
		{
			return;
		}

		if (previous.State != entry.View.State
			|| QuestHintDisplay.IsVisible(previous) != QuestHintDisplay.IsVisible(entry.View))
		{
			ChangeSelectedItem(item);
		}
		else if (QuestHintDisplay.IsVisible(entry.View))
		{
			_questHint.SetEntry(entry);
		}
		else
		{
			_questDetail.RefreshObjectives(entry.View);
			_questDetail.RefreshActions();
		}
	}

	/// <summary>
	/// 改变选中的任务
	/// </summary>
	/// <param name="item"></param>
	public void ChangeSelectedItem(UIQuestItem item)
	{
		// 更新选中的任务
		var oldSelectedItem = SelectedItem;
		_selectedQuest = item?.View.Identity;

		// 更新选中的任务的颜色
		oldSelectedItem?.OnUnselected();
		SelectedItem?.OnSelected();

		_questHint.SetEntry(item?.Entry);
		_questDetail.Info.IsVisible = !_questHint.IsVisible;
		_questDetail.RefreshActions();
		_questDetail.SetQuestDetail(item);

		if (item is not null && item.View.State == QuestViewState.Failed)
		{
			_questDetail.AnimationState = 3;
			var fail = new UIQuestOperationFail(QuestText.Get("UI.OperationFailed"), yesText: QuestText.Get("UI.OK"));
			DetailTip.Show(fail);
		}
		else
		{
			_questDetail.AnimationState = 0;
			_questDetail.AnimationTimer = 0;
			DetailTip.HideCurrent();
		}
	}

	public override void Draw(SpriteBatch sb)
	{
		base.Draw(sb);
		// Draw tooltip
		if (_isMouseOverMiddle)
		{
			Rectangle frame = _containerMiddle.Info.HitBox;
			Rectangle rightBound = frame;
			rightBound.X += frame.Width;
			rightBound.Width = 2;
			Rectangle leftBound = frame;
			leftBound.X -= 2;
			leftBound.Width = 2;
			leftBound.Y += leftBound.Height - (int)_questList.Info.Height.Pixel + 4;
			leftBound.Height = (int)_questList.Info.Height.Pixel - 4;
			sb.Draw(ModAsset.White.Value, rightBound, Color.White);
			sb.Draw(ModAsset.White.Value, leftBound, Color.White);
		}
		if (!string.IsNullOrEmpty(MouseText))
		{
			var pos = Main.MouseScreen + new Vector2(10f, 18f);
			var textSize = FontAssets.MouseText.Value.MeasureString(MouseText);

			if (pos.X + textSize.X > Main.screenWidth)
			{
				pos.X = Main.screenWidth - textSize.X;
			}
			if (pos.Y + textSize.Y > Main.screenHeight)
			{
				pos.Y = Main.screenHeight - textSize.Y;
			}
			if (pos.X < 0)
			{
				pos.X = 0;
			}
			if (pos.Y < 0)
			{
				pos.Y = 0;
			}

			var PanelColor = new Color(191, 106, 106);
			Texture2D texture = ModAsset.Panel.Value;
			var textureSize = new Point(texture.Width, texture.Height);
			var rectangle = new Rectangle((int)pos.X, (int)pos.Y, (int)textSize.X, (int)textSize.Y);

			// Draw 4 corners
			sb.Draw(texture, new Vector2(rectangle.X, rectangle.Y), new Rectangle(0, 0, 6, 6), PanelColor);
			sb.Draw(texture, new Vector2(rectangle.X + rectangle.Width - 6, rectangle.Y), new Rectangle(textureSize.X - 6, 0, 6, 6), PanelColor);
			sb.Draw(texture, new Vector2(rectangle.X, rectangle.Y + rectangle.Height - 6), new Rectangle(0, textureSize.Y - 6, 6, 6), PanelColor);
			sb.Draw(texture, new Vector2(rectangle.X + rectangle.Width - 6, rectangle.Y + rectangle.Height - 6), new Rectangle(textureSize.X - 6, textureSize.Y - 6, 6, 6), PanelColor);

			// Draw main part
			sb.Draw(texture, new Rectangle(rectangle.X + 6, rectangle.Y, rectangle.Width - 12, 6), new Rectangle(6, 0, textureSize.X - 12, 6), PanelColor);
			sb.Draw(texture, new Rectangle(rectangle.X + 6, rectangle.Y + rectangle.Height - 6, rectangle.Width - 12, 6), new Rectangle(6, textureSize.Y - 6, textureSize.X - 12, 6), PanelColor);
			sb.Draw(texture, new Rectangle(rectangle.X, rectangle.Y + 6, 6, rectangle.Height - 12), new Rectangle(0, 6, 6, textureSize.Y - 12), PanelColor);
			sb.Draw(texture, new Rectangle(rectangle.X + rectangle.Width - 6, rectangle.Y + 6, 6, rectangle.Height - 12), new Rectangle(textureSize.X - 6, 6, 6, textureSize.Y - 12), PanelColor);
			sb.Draw(texture, new Rectangle(rectangle.X + 6, rectangle.Y + 6, rectangle.Width - 12, rectangle.Height - 12), new Rectangle(6, 6, textureSize.X - 12, textureSize.Y - 12), PanelColor);

			// Draw text
			sb.DrawString(FontAssets.MouseText.Value, MouseText, pos + new Vector2(0f, 5f), Color.Cyan);

			MouseText = string.Empty;
		}
	}
}
