using Terraria.UI;

namespace Everglow.Commons.UI;

public sealed class MouseHintSystem : ModSystem
{
	private const int TicksPerFrame = 30;

	private int rightClickTimeLeft;
	private int animationTicks;
	private LegacyGameInterfaceLayer hintLayer;

	public static MouseHintSystem Instance => ModContent.GetInstance<MouseHintSystem>();

	public override void Load()
	{
		if (!Main.dedServ)
		{
			hintLayer = new LegacyGameInterfaceLayer("Everglow: Mouse Hint", DrawHint, InterfaceScaleType.UI);
		}
	}

	public void ShowRightClick(int durationTicks)
	{
		if (!Main.dedServ)
		{
			rightClickTimeLeft = Math.Max(rightClickTimeLeft, durationTicks);
		}
	}

	public override void UpdateUI(GameTime gameTime)
	{
		if (rightClickTimeLeft > 0)
		{
			rightClickTimeLeft--;
			animationTicks = rightClickTimeLeft == 0 ? 0 : (animationTicks + 1) % (2 * TicksPerFrame);
		}
	}

	public override void OnWorldUnload()
	{
		rightClickTimeLeft = 0;
		animationTicks = 0;
	}

	public override void ModifyInterfaceLayers(List<GameInterfaceLayer> layers)
	{
		if (rightClickTimeLeft == 0)
		{
			return;
		}

		int index = layers.FindIndex(layer => layer.Name == "Vanilla: Mouse Text");
		if (index >= 0)
		{
			layers.Insert(index, hintLayer);
		}
	}

	private bool DrawHint()
	{
		Texture2D icon = ModAsset.RightClickFrames.Value;
		Rectangle frame = icon.Frame(1, 2, 0, animationTicks / TicksPerFrame);
		Vector2 mouse = Main.MouseScreen;
		float x = mouse.X + 20 + frame.Width <= Main.screenWidth ? mouse.X + 20 : mouse.X - 20 - frame.Width;
		float y = mouse.Y >= frame.Height + 8 ? mouse.Y - 8 - frame.Height : mouse.Y + 8;
		Main.spriteBatch.Draw(icon, new Vector2(x, y), frame, Color.White);
		return true;
	}
}
