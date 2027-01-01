using Terraria.UI;

namespace Everglow.Commons.UI;

public sealed class MouseHintSystem : ModSystem
{
	private const int TicksPerFrame = 30;

	private int clickTimeLeft;
	private int animationTicks;
	private ClickType clickType;
	private LegacyGameInterfaceLayer hintLayer;

	private enum ClickType
	{
		Left,
		Middle,
		Right,
	}

	public static MouseHintSystem Instance => ModContent.GetInstance<MouseHintSystem>();

	public override void Load()
	{
		if (!Main.dedServ)
		{
			hintLayer = new LegacyGameInterfaceLayer("Everglow: Mouse Hint", DrawHint, InterfaceScaleType.UI);
		}
	}

	public void ShowLeftClick(int durationTicks) => ShowClick(ClickType.Left, durationTicks);

	public void ShowMiddleClick(int durationTicks) => ShowClick(ClickType.Middle, durationTicks);

	public void ShowRightClick(int durationTicks) => ShowClick(ClickType.Right, durationTicks);

	public override void UpdateUI(GameTime gameTime)
	{
		if (clickTimeLeft > 0)
		{
			clickTimeLeft--;
			animationTicks = clickTimeLeft == 0 ? 0 : (animationTicks + 1) % (2 * TicksPerFrame);
		}
	}

	public override void OnWorldUnload()
	{
		clickTimeLeft = 0;
		animationTicks = 0;
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
	{
		if (clickTimeLeft == 0)
		{
			return;
		}

		int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
		if (index >= 0)
		{
			layers.Insert(index, hintLayer);
		}
	}

	private void ShowClick(ClickType type, int durationTicks)
	{
		if (!Main.dedServ && durationTicks > 0)
		{
			clickType = type;
			clickTimeLeft = Math.Max(clickTimeLeft, durationTicks);
		}
	}

	private bool DrawHint()
	{
		Texture2D icon = ModAsset.MouseClickFrames.Value;
		Rectangle frame = icon.Frame(3, 2, (int)clickType, 1);
		Rectangle frame_glow = icon.Frame(3, 2, (int)clickType, 0);
		Vector2 mouse = Main.MouseScreen;
		float x = mouse.X + 20 + frame.Width <= Main.screenWidth ? mouse.X + 20 : mouse.X - 20 - frame.Width;
		float y = mouse.Y >= frame.Height + 8 ? mouse.Y - 8 - frame.Height : mouse.Y + 8;
		Main.spriteBatch.Draw(icon, new Vector2(x, y), frame, Main.MouseBorderColor);
		Main.spriteBatch.Draw(icon, new Vector2(x, y), frame_glow, Main.mouseColor * (MathF.Sin(animationTicks / (float)TicksPerFrame * MathHelper.TwoPi) * 0.5f + 0.5f));
		return true;
	}
}
