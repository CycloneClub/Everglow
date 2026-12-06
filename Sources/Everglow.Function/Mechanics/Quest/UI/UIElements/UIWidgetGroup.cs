using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements;

public class UIWidgetGroup : BaseElement
{
	private readonly List<UIQuestWidget> _widgets = [];

	public int WidgetCount { get; private set; }

	public void SetSources(params QuestSourceBase[] sources)
	{
		QuestSourceBase[] activeSources = sources?.Where(source => source is not null).ToArray() ?? [];
		while (_widgets.Count < activeSources.Length)
		{
			var widget = new UIQuestWidget();
			if (!Register(widget))
			{
				throw new InvalidOperationException("Could not register a quest source widget.");
			}
			_widgets.Add(widget);
		}

		for (int i = 0; i < _widgets.Count; i++)
		{
			bool isActive = i < activeSources.Length;
			_widgets[i].SetSource(isActive ? activeSources[i] : null);
			_widgets[i].Info.IsVisible = isActive;
		}

		WidgetCount = activeSources.Length;
		Info.IsVisible = WidgetCount > 0;
	}

	public override void Calculation()
	{
		float widgetWidth = Info.Width.Pixel;
		float widgetHeight = Info.Height.Pixel;
		float badgeCount = Math.Max(0, WidgetCount - 1);
		int badgeColumns = Math.Max(1, (int)Math.Ceiling(Math.Sqrt(badgeCount)));
		int badgeRows = badgeCount == 0 ? 1 : (int)Math.Ceiling(badgeCount / badgeColumns);
		float badgeSize = Math.Min(
			Math.Min(widgetWidth, widgetHeight) * 0.3f,
			Math.Min(widgetWidth * 0.8f / badgeColumns, widgetHeight * 0.8f / badgeRows));
		float badgeGap = Math.Min(widgetWidth, widgetHeight) * 0.02f;

		for (int i = 0; i < WidgetCount; i++)
		{
			UIQuestWidget widget = _widgets[i];
			if (i == 0)
			{
				widget.Info.Width.SetValue(widgetWidth);
				widget.Info.Height.SetValue(widgetHeight);
				widget.Info.Left.SetEmpty();
				widget.Info.Top.SetEmpty();
				continue;
			}

			int badgeIndex = i - 1;
			int column = badgeIndex % badgeColumns;
			int row = badgeIndex / badgeColumns;
			widget.Info.Width.SetValue(badgeSize);
			widget.Info.Height.SetValue(badgeSize);
			widget.Info.Left.SetValue(widgetWidth - badgeSize - widgetWidth * 0.1f - column * (badgeSize + badgeGap));
			widget.Info.Top.SetValue(widgetHeight - badgeSize - widgetHeight * 0.1f - row * (badgeSize + badgeGap));
		}

		base.Calculation();
	}
}
