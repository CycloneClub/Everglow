using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.Presentation;
using Everglow.Commons.UI.UIElements;
using Everglow.Commons.Utilities;

namespace Everglow.Commons.Mechanics.Quest.UI.UIElements.QuestDetail;

public class UIQuestHint : UIBlock
{
	private const int Columns = 3;

	private static readonly Action<SpriteBatch, Rectangle, Texture2D, Rectangle, QuestClue.Alignment, bool, QuestCluePaperDrawer.TapePlacement>[] PaperDrawers =
	[
		QuestCluePaperDrawer.DrawHatchedAccordion,
		QuestCluePaperDrawer.DrawCharcoalFoldedCorner,
		QuestCluePaperDrawer.DrawWaterStainedFoldedCorner,
		QuestCluePaperDrawer.DrawDitheredCurledEdge,
		QuestCluePaperDrawer.DrawCharcoalCrumpledPaper,
		QuestCluePaperDrawer.DrawCharcoalMapFold,
		QuestCluePaperDrawer.DrawDitheredMapFold,
	];

	// 从左下逆时针排列。Anchor 是贴纸左上角在格内可移动空间中的固定比例。
	private static readonly (int Column, bool TopRow, Vector2 Anchor)[] CluePositions = new (int, bool, Vector2)[QuestHintDisplay.MaxClues]
	{
		(0, false, new(0.37f, 0.34f)),
		(1, false, new(0.50f, 0.79f)),
		(2, false, new(0.65f, 0.39f)),
		(2, true, new(0.65f, 0.62f)),
		(1, true, new(0.50f, 0.18f)),
		(0, true, new(0.35f, 0.58f)),
	};

	private readonly int[] _combinations = Enumerable.Range(0, PaperDrawers.Length * QuestCluePaperDrawer.TapeCount).ToArray();
	private QuestPresentationEntry _entry;
	private UITextPlus _title;
	private UITextPlus _hint;
	private UIQuestActionButton _actionButton;
	private float _layoutWidth = -1f;
	private float _fontSize;

	public UIQuestHint()
	{
		Info.IsVisible = false;
		Info.IsSensitive = true;
		Info.InteractiveMask = true;
		Info.HiddenOverflow = true;
		Info.SetMargin(0);
		PanelColor = new Color(224, 216, 196);
		BorderColor = new Color(110, 94, 70);
	}

	public override void OnInitialization()
	{
		base.OnInitialization();

		_title = new UITextPlus(string.Empty);
		_hint = new UITextPlus(string.Empty);
		_title.CenterX = _hint.CenterX = PositionStyle.Half;
		Register(_title);
		Register(_hint);
		_actionButton = new UIQuestActionButton(action => QuestContainer.Service.TryExecute(action));
		Register(_actionButton);
		SetEntry(_entry);
	}

	public void SetEntry(QuestPresentationEntry entry)
	{
		var quest = entry?.View;
		bool changedQuest = _entry?.View.Identity != quest?.Identity;
		bool wasVisible = Info.IsVisible;
		_entry = entry;
		Info.IsVisible = QuestHintDisplay.IsVisible(quest);
		if (Info.IsVisible && (changedQuest || !wasVisible))
		{
			Random.Shared.Shuffle(_combinations);
		}
		if (_title is null)
		{
			return;
		}

		bool hadAction = _actionButton.IsVisible;
		_actionButton.SetEntry(entry);
		_actionButton.Info.IsVisible = entry is not null && entry.Actions.Count > 0;

		string title = QuestHintDisplay.GetDisplayName(quest);
		string hint = QuestHintDisplay.GetHint(quest);
		if (changedQuest || hadAction != _actionButton.IsVisible || _title.Text != title || _hint.Text != hint)
		{
			_title.Text = title;
			_hint.Text = hint;
			_layoutWidth = -1f;
			Calculation();
		}
	}

	public override void Calculation()
	{
		base.Calculation();
		if (_title is null)
		{
			return;
		}

		float margin = 36f * QuestContainer.Scale;
		float width = Math.Max(1f, Info.Size.X - 2f * margin);
		float fontSize = 30f * QuestContainer.Scale;
		if (_layoutWidth != width || _fontSize != fontSize)
		{
			_layoutWidth = width;
			_fontSize = fontSize;
			FormatText(_title, fontSize * 1.2f, width);
			FormatText(_hint, fontSize, width);
		}

		float buttonHeight = 40f * QuestContainer.Scale;
		_actionButton.Info.Width.SetValue(Math.Min(width, 240f * QuestContainer.Scale));
		_actionButton.Info.Height.SetValue(buttonHeight);
		_actionButton.Info.Left.SetValue(-_actionButton.Info.Width.Pixel / 2f, 0.5f);
		_actionButton.Info.Top.SetValue(-margin - buttonHeight, 1f);
		_actionButton.Calculation();

		float contentOffset = _actionButton.IsVisible ? -(buttonHeight + margin) / 2f : 0f;
		float titleHeight = _title.Info.Height.Pixel;
		float hintHeight = _hint.Info.Height.Pixel;
		float spacing = titleHeight > 0f && hintHeight > 0f ? margin : 0f;
		_title.CenterY = (contentOffset - (hintHeight + spacing) / 2f, 0.5f);
		_hint.CenterY = (contentOffset + (titleHeight + spacing) / 2f, 0.5f);
		_title.Calculation();
		_hint.Calculation();
	}

	protected override void DrawSelf(SpriteBatch sb)
	{
		base.DrawSelf(sb);
		int count = QuestHintDisplay.GetVisibleClueCount(_entry?.View);
		if (Main.dedServ || _title is null || count == 0)
		{
			return;
		}

		var bounds = Info.HitBox;
		int gap = Math.Max(1, (int)(12f * QuestContainer.Scale));
		int top = bounds.Top + gap;
		int bottom = (_actionButton.IsVisible ? _actionButton.Info.TotalHitBox.Top : bounds.Bottom) - gap;
		int textTop = _title.Info.TotalHitBox.Top - gap;
		int textBottom = _hint.Info.TotalHitBox.Bottom + gap;
		int slotWidth = (bounds.Width - 2 * gap) / Columns;
		int availableSide = Math.Min(slotWidth, Math.Min(textTop - top, bottom - textBottom));
		int side = Math.Min((int)(168f * QuestContainer.Scale), (int)(availableSide * 0.88f));
		if (side <= 0)
		{
			return;
		}

		int tapeCount = QuestCluePaperDrawer.TapeCount;
		for (int i = 0; i < count; i++)
		{
			int combination = _combinations[i];
			var (column, topRow, anchor) = CluePositions[i];
			int left = bounds.Left + gap + column * slotWidth;
			int rowTop = topRow ? top : textBottom;
			int rowBottom = topRow ? textTop : bottom;
			int x = left + (int)((slotWidth - side) * anchor.X);
			int y = rowTop + (int)((rowBottom - rowTop - side) * anchor.Y);
			var drawPaper = PaperDrawers[combination / tapeCount];
			var tape = (QuestCluePaperDrawer.TapePlacement)(combination % tapeCount);
			var clue = _entry.View.HintClues[i];
			var texture = clue.Texture;
			if (texture is not null)
			{
				drawPaper(sb, new Rectangle(x, y, side, side), texture, clue.GetSourceRectangle(texture), clue.Align, clue.Fill, tape);
			}
		}
	}

	private static void FormatText(UITextPlus text, float fontSize, float width)
	{
		text.StringDrawer.DefaultParameters.SetParameter("FontSize", fontSize);
		text.StringDrawer.DefaultParameters.SetParameter("Color", "45,38,33,255");
		text.StringDrawer.Init(text.Text);
		text.StringDrawer.SetWordWrap(width);
		text.Calculation();
	}
}

/// <summary>
/// 在已经开始的 UI SpriteBatch 中绘制带胶带的线索纸。传入内容贴图，纸张会在目标区域内等比居中。
/// </summary>
public static class QuestCluePaperDrawer
{
	public enum TapePlacement
	{
		TopEdge,
		UpperLeft,
		InsetUpperLeft,
		Inset30Degrees,
		Inset51Degrees,
		Inset60Degrees,
	}

	// 410 × 410 的纸样坐标；角度相对于原始斜胶带。
	private static readonly (Vector2 Center, float Rotation)[] TapePoses =
	[
		(new(234, 90), 32.2f),
		(new(111, 112), 8f),
		(new(122, 123), 8f),
		(new(122, 123), 20.3f),
		(new(122, 123), -0.7f),
		(new(122, 123), -9.7f),
	];

	internal static int TapeCount => TapePoses.Length;

	/// <summary>绘制风琴折纸，用短排线标出折痕的暗面。</summary>
	public static void DrawHatchedAccordion(SpriteBatch sb, Rectangle bounds, Texture2D portrait, TapePlacement tape = TapePlacement.UpperLeft)
		=> DrawHatchedAccordion(sb, bounds, portrait, portrait.Bounds, QuestClue.Alignment.Bottom, false, tape);

	public static void DrawHatchedAccordion(SpriteBatch sb, Rectangle bounds, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill, TapePlacement tape = TapePlacement.UpperLeft)
	{
		if (Main.dedServ || bounds.Width <= 0 || bounds.Height <= 0 || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		var paper = FitSquare(bounds);
		Texture2D frame = ModAsset.ClueFrame.Value;
		Effect effect = ModAsset.QuestCluePaper.Value;
		var state = sb.GetState().Value with { SortMode = SpriteSortMode.Immediate, Effect = effect, SamplerState = SamplerState.PointClamp };
		var previousTexture = sb.GraphicsDevice.Textures[1];
		var previousSampler = sb.GraphicsDevice.SamplerStates[1];
		try
		{
			using var scope = state.BeginScope(sb);
			effect.CurrentTechnique = effect.Techniques[nameof(DrawHatchedAccordion)];
			SetImage(effect, texture, source, align, fill);

			var shadow = paper;
			shadow.Offset(Math.Max(1, paper.Width * 3 / 410), Math.Max(1, paper.Height * 5 / 410));
			sb.Draw(frame, shadow, Color.Black * 0.38f);
			sb.Draw(frame, paper, Color.White);
		}
		finally
		{
			sb.GraphicsDevice.Textures[1] = previousTexture;
			sb.GraphicsDevice.SamplerStates[1] = previousSampler;
		}

		DrawTape(sb, paper, tape);
	}

	/// <summary>绘制右上角翻起、纸边带炭粉擦痕的线索纸。</summary>
	public static void DrawCharcoalFoldedCorner(SpriteBatch sb, Rectangle bounds, Texture2D portrait, TapePlacement tape = TapePlacement.UpperLeft)
		=> DrawCharcoalFoldedCorner(sb, bounds, portrait, portrait.Bounds, QuestClue.Alignment.Bottom, false, tape);

	public static void DrawCharcoalFoldedCorner(SpriteBatch sb, Rectangle bounds, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill, TapePlacement tape = TapePlacement.UpperLeft)
	{
		if (Main.dedServ || bounds.Width <= 0 || bounds.Height <= 0 || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		var paper = FitSquare(bounds);
		Texture2D frame = ModAsset.ClueFrame.Value;
		Effect effect = ModAsset.QuestCluePaper.Value;
		var state = sb.GetState().Value with { SortMode = SpriteSortMode.Immediate, Effect = effect, SamplerState = SamplerState.PointClamp };
		var previousTexture = sb.GraphicsDevice.Textures[1];
		var previousSampler = sb.GraphicsDevice.SamplerStates[1];
		try
		{
			using var scope = state.BeginScope(sb);
			effect.CurrentTechnique = effect.Techniques[nameof(DrawCharcoalFoldedCorner)];
			SetImage(effect, texture, source, align, fill);

			var shadow = paper;
			shadow.Offset(Math.Max(1, paper.Width * 3 / 410), Math.Max(1, paper.Height * 5 / 410));
			sb.Draw(frame, shadow, Color.Black * 0.38f);
			sb.Draw(frame, paper, Color.White);
		}
		finally
		{
			sb.GraphicsDevice.Textures[1] = previousTexture;
			sb.GraphicsDevice.SamplerStates[1] = previousSampler;
		}

		DrawTape(sb, paper, tape);
	}

	/// <summary>绘制右上角翻起、下缘带泥水渍的线索纸。</summary>
	public static void DrawWaterStainedFoldedCorner(SpriteBatch sb, Rectangle bounds, Texture2D portrait, TapePlacement tape = TapePlacement.UpperLeft)
		=> DrawWaterStainedFoldedCorner(sb, bounds, portrait, portrait.Bounds, QuestClue.Alignment.Bottom, false, tape);

	public static void DrawWaterStainedFoldedCorner(SpriteBatch sb, Rectangle bounds, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill, TapePlacement tape = TapePlacement.UpperLeft)
	{
		if (Main.dedServ || bounds.Width <= 0 || bounds.Height <= 0 || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		var paper = FitSquare(bounds);
		Texture2D frame = ModAsset.ClueFrame.Value;
		Effect effect = ModAsset.QuestCluePaper.Value;
		var state = sb.GetState().Value with { SortMode = SpriteSortMode.Immediate, Effect = effect, SamplerState = SamplerState.PointClamp };
		var previousTexture = sb.GraphicsDevice.Textures[1];
		var previousSampler = sb.GraphicsDevice.SamplerStates[1];
		try
		{
			using var scope = state.BeginScope(sb);
			effect.CurrentTechnique = effect.Techniques[nameof(DrawWaterStainedFoldedCorner)];
			SetImage(effect, texture, source, align, fill);

			var shadow = paper;
			shadow.Offset(Math.Max(1, paper.Width * 3 / 410), Math.Max(1, paper.Height * 5 / 410));
			sb.Draw(frame, shadow, Color.Black * 0.38f);
			sb.Draw(frame, paper, Color.White);
		}
		finally
		{
			sb.GraphicsDevice.Textures[1] = previousTexture;
			sb.GraphicsDevice.SamplerStates[1] = previousSampler;
		}

		DrawTape(sb, paper, tape);
	}

	/// <summary>绘制右边缘微卷的线索纸，用棋盘抖色表现卷边阴影。</summary>
	public static void DrawDitheredCurledEdge(SpriteBatch sb, Rectangle bounds, Texture2D portrait, TapePlacement tape = TapePlacement.UpperLeft)
		=> DrawDitheredCurledEdge(sb, bounds, portrait, portrait.Bounds, QuestClue.Alignment.Bottom, false, tape);

	public static void DrawDitheredCurledEdge(SpriteBatch sb, Rectangle bounds, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill, TapePlacement tape = TapePlacement.UpperLeft)
	{
		if (Main.dedServ || bounds.Width <= 0 || bounds.Height <= 0 || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		var paper = FitSquare(bounds);
		Texture2D frame = ModAsset.ClueFrame.Value;
		Effect effect = ModAsset.QuestCluePaper.Value;
		var state = sb.GetState().Value with { SortMode = SpriteSortMode.Immediate, Effect = effect, SamplerState = SamplerState.PointClamp };
		var previousTexture = sb.GraphicsDevice.Textures[1];
		var previousSampler = sb.GraphicsDevice.SamplerStates[1];
		try
		{
			using var scope = state.BeginScope(sb);
			effect.CurrentTechnique = effect.Techniques[nameof(DrawDitheredCurledEdge)];
			SetImage(effect, texture, source, align, fill);

			var shadow = paper;
			shadow.Offset(Math.Max(1, paper.Width * 3 / 410), Math.Max(1, paper.Height * 5 / 410));
			sb.Draw(frame, shadow, Color.Black * 0.38f);
			sb.Draw(frame, paper, Color.White);
		}
		finally
		{
			sb.GraphicsDevice.Textures[1] = previousTexture;
			sb.GraphicsDevice.SamplerStates[1] = previousSampler;
		}

		DrawTape(sb, paper, tape);
	}

	/// <summary>绘制局部揉皱、纸边带炭粉擦痕的线索纸。</summary>
	public static void DrawCharcoalCrumpledPaper(SpriteBatch sb, Rectangle bounds, Texture2D portrait, TapePlacement tape = TapePlacement.UpperLeft)
		=> DrawCharcoalCrumpledPaper(sb, bounds, portrait, portrait.Bounds, QuestClue.Alignment.Bottom, false, tape);

	public static void DrawCharcoalCrumpledPaper(SpriteBatch sb, Rectangle bounds, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill, TapePlacement tape = TapePlacement.UpperLeft)
	{
		if (Main.dedServ || bounds.Width <= 0 || bounds.Height <= 0 || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		var paper = FitSquare(bounds);
		Texture2D frame = ModAsset.ClueFrame.Value;
		Effect effect = ModAsset.QuestCluePaper.Value;
		var state = sb.GetState().Value with { SortMode = SpriteSortMode.Immediate, Effect = effect, SamplerState = SamplerState.PointClamp };
		var previousTexture = sb.GraphicsDevice.Textures[1];
		var previousSampler = sb.GraphicsDevice.SamplerStates[1];
		try
		{
			using var scope = state.BeginScope(sb);
			effect.CurrentTechnique = effect.Techniques[nameof(DrawCharcoalCrumpledPaper)];
			SetImage(effect, texture, source, align, fill);

			var shadow = paper;
			shadow.Offset(Math.Max(1, paper.Width * 3 / 410), Math.Max(1, paper.Height * 5 / 410));
			sb.Draw(frame, shadow, Color.Black * 0.38f);
			sb.Draw(frame, paper, Color.White);
		}
		finally
		{
			sb.GraphicsDevice.Textures[1] = previousTexture;
			sb.GraphicsDevice.SamplerStates[1] = previousSampler;
		}

		DrawTape(sb, paper, tape);
	}

	/// <summary>绘制带纵横交叉折痕的地图折纸，纸边留有炭粉擦痕。</summary>
	public static void DrawCharcoalMapFold(SpriteBatch sb, Rectangle bounds, Texture2D portrait, TapePlacement tape = TapePlacement.UpperLeft)
		=> DrawCharcoalMapFold(sb, bounds, portrait, portrait.Bounds, QuestClue.Alignment.Bottom, false, tape);

	public static void DrawCharcoalMapFold(SpriteBatch sb, Rectangle bounds, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill, TapePlacement tape = TapePlacement.UpperLeft)
	{
		if (Main.dedServ || bounds.Width <= 0 || bounds.Height <= 0 || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		var paper = FitSquare(bounds);
		Texture2D frame = ModAsset.ClueFrame.Value;
		Effect effect = ModAsset.QuestCluePaper.Value;
		var state = sb.GetState().Value with { SortMode = SpriteSortMode.Immediate, Effect = effect, SamplerState = SamplerState.PointClamp };
		var previousTexture = sb.GraphicsDevice.Textures[1];
		var previousSampler = sb.GraphicsDevice.SamplerStates[1];
		try
		{
			using var scope = state.BeginScope(sb);
			effect.CurrentTechnique = effect.Techniques[nameof(DrawCharcoalMapFold)];
			SetImage(effect, texture, source, align, fill);

			var shadow = paper;
			shadow.Offset(Math.Max(1, paper.Width * 3 / 410), Math.Max(1, paper.Height * 5 / 410));
			sb.Draw(frame, shadow, Color.Black * 0.38f);
			sb.Draw(frame, paper, Color.White);
		}
		finally
		{
			sb.GraphicsDevice.Textures[1] = previousTexture;
			sb.GraphicsDevice.SamplerStates[1] = previousSampler;
		}

		DrawTape(sb, paper, tape);
	}

	/// <summary>绘制带纵横交叉折痕的地图折纸，用棋盘抖色表现折面阴影。</summary>
	public static void DrawDitheredMapFold(SpriteBatch sb, Rectangle bounds, Texture2D portrait, TapePlacement tape = TapePlacement.UpperLeft)
		=> DrawDitheredMapFold(sb, bounds, portrait, portrait.Bounds, QuestClue.Alignment.Bottom, false, tape);

	public static void DrawDitheredMapFold(SpriteBatch sb, Rectangle bounds, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill, TapePlacement tape = TapePlacement.UpperLeft)
	{
		if (Main.dedServ || bounds.Width <= 0 || bounds.Height <= 0 || source.Width <= 0 || source.Height <= 0)
		{
			return;
		}

		var paper = FitSquare(bounds);
		Texture2D frame = ModAsset.ClueFrame.Value;
		Effect effect = ModAsset.QuestCluePaper.Value;
		var state = sb.GetState().Value with { SortMode = SpriteSortMode.Immediate, Effect = effect, SamplerState = SamplerState.PointClamp };
		var previousTexture = sb.GraphicsDevice.Textures[1];
		var previousSampler = sb.GraphicsDevice.SamplerStates[1];
		try
		{
			using var scope = state.BeginScope(sb);
			effect.CurrentTechnique = effect.Techniques[nameof(DrawDitheredMapFold)];
			SetImage(effect, texture, source, align, fill);

			var shadow = paper;
			shadow.Offset(Math.Max(1, paper.Width * 3 / 410), Math.Max(1, paper.Height * 5 / 410));
			sb.Draw(frame, shadow, Color.Black * 0.38f);
			sb.Draw(frame, paper, Color.White);
		}
		finally
		{
			sb.GraphicsDevice.Textures[1] = previousTexture;
			sb.GraphicsDevice.SamplerStates[1] = previousSampler;
		}

		DrawTape(sb, paper, tape);
	}

	private static void DrawTape(SpriteBatch sb, Rectangle paper, TapePlacement placement)
	{
		Texture2D tape = ModAsset.ClueAdhesiceTape.Value;
		float scale = paper.Width / 410f;
		var pose = TapePoses[(int)placement];
		Vector2 center = paper.TopLeft() + pose.Center * scale;
		sb.Draw(tape, center, null, Color.White * 0.73f, MathHelper.ToRadians(pose.Rotation),
			tape.Size() * 0.5f, scale * (183f / 176f), SpriteEffects.None, 0f);
	}

	private static void SetImage(Effect effect, Texture2D texture, Rectangle source, QuestClue.Alignment align, bool fill)
	{
		var size = source.Size() * (fill
			? Math.Max(73f / source.Width, 73f / source.Height)
			: Math.Min(60.5f / source.Width, 60.25f / source.Height));
		var origin = (new Vector2(75f) - size) * 0.5f;
		if (align == QuestClue.Alignment.Bottom)
		{
			origin.Y = (fill ? 74f : 75.75f) - size.Y;
		}

		Vector2 textureSize = texture.Size();
		effect.Parameters["uPortrait"].SetValue(texture);
		effect.Parameters["uPortraitSize"].SetValue(size);
		effect.Parameters["uImageOrigin"].SetValue(origin);
		effect.Parameters["uSourceUV"].SetValue(new Vector4(source.X / textureSize.X, source.Y / textureSize.Y,
			source.Width / textureSize.X, source.Height / textureSize.Y));
	}

	private static Rectangle FitSquare(Rectangle bounds)
	{
		int side = Math.Min(bounds.Width, bounds.Height);
		return new Rectangle(bounds.X + (bounds.Width - side) / 2, bounds.Y + (bounds.Height - side) / 2, side, side);
	}
}
