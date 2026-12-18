using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.UI.UIElements;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements.QuestDetail;

public class UIQuestSource : BaseElement
{
	internal static float TopPadding => 60f * QuestContainer.Scale;

	private readonly UIQuestWidget _primary = new();
	private readonly UIQuestWidget _secondary = new() { IsSubSource = true };

	public override void OnInitialization()
	{
		base.OnInitialization();
		Register(_primary);
		_secondary.Info.InteractiveMask = true;
		Register(_secondary);
		SetSources(null, null);
	}

	public void SetSources(QuestSourceBase source, QuestSourceBase subSource)
	{
		_primary.SetSource(source);
		_secondary.SetSource(subSource);
		Info.IsVisible = source is not null;
	}

	public override void Calculation()
	{
		float width = Info.Width.Pixel;
		float height = Info.Height.Pixel - TopPadding;
		float size = Math.Max(0f, Math.Min(width, height));
		float left = (width - size) / 2f;
		float top = TopPadding + (height - size) / 2f;
		Layout(_primary, left, top, size);

		// 副来源覆盖主肖像右上角，窄面板下向内收，避免超出可交互范围。
		float badgeSize = size * 0.4f;
		float badgeLeft = Math.Min(left + size - badgeSize / 2f, width - badgeSize);
		Layout(_secondary, badgeLeft, top - badgeSize / 2f, badgeSize);
		base.Calculation();
	}

	private static void Layout(UIQuestWidget widget, float left, float top, float size)
	{
		widget.Info.Width.SetValue(size);
		widget.Info.Height.SetValue(size);
		widget.Info.Left.SetValue(left);
		widget.Info.Top.SetValue(top);
	}
}
