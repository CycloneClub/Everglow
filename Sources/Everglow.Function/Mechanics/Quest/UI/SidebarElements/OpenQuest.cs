using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.Hooks;
using Everglow.Commons.Mechanics.Quest.UI;
using Everglow.Commons.UI.UIContainers.Sidebar;
using Everglow.Commons.UI.UIContainers.Sidebar.SidebarElements;
using Everglow.Commons.UI.UIElements;
using Terraria.GameContent;

namespace Everglow.Commons.Mechanics.Quest.UI.SidebarElements;

internal class OpenQuest : ISidebarElement
{
	public Texture2D Icon => ModAsset.OpenQuest.Value;

	public string Tooltip => QuestText.Get("UI.OpenPanel");

	public bool Visible => true;

	internal static void AttachHint()
	{
		// 侧边栏跨角色复用。气泡在收起箭头之后绘制，位置只跟随任务按钮。
		var sidebar = SidebarContainer.Instance;
		if (!sidebar.ChildrenElements.Any(child => child is PanelHint) && FindButton(sidebar) is { } button)
		{
			sidebar.Register(new PanelHint(button));
		}
	}

	private static SidebarUIElement FindButton(BaseElement parent)
	{
		foreach (var child in parent.ChildrenElements)
		{
			if (child is SidebarUIElement { BaseInfo: OpenQuest } button)
			{
				return button;
			}

			if (FindButton(child) is { } found)
			{
				return found;
			}
		}

		return null;
	}

	public void Invoke()
	{
		if (QuestContainer.Instance.IsVisible)
		{
			QuestContainer.Instance.Close();
		}
		else
		{
			QuestContainer.Instance.Show();
		}
	}

	private sealed class PanelHint : BaseElement
	{
		private readonly SidebarUIElement button;

		public PanelHint(SidebarUIElement button)
		{
			this.button = button;
			Info.CanBeInteract = false;
		}

		public override void Draw(SpriteBatch sb)
		{
			if (Main.dedServ || Main.gameMenu || Main.gamePaused || Main.hideUI || Main.mapFullscreen
				|| !button.IsVisible || button.IsMoveing || button.HitBox.Left < 0)
			{
				return;
			}

			Player player = Main.LocalPlayer;
			if (!player.active || player.dead || player.talkNPC >= 0 || QuestContainer.Instance.IsVisible
				|| !player.GetModPlayer<QuestPlayer>().TryShowQuestPanelHint(Main.GameUpdateCount))
			{
				return;
			}

			string text = QuestText.Get("UI.OpenPanelHint");
			Vector2 size = FontAssets.MouseText.Value.MeasureString(text);
			const int pointerWidth = 12;
			int tipX = button.HitBox.Right + 2;
			int left = tipX + pointerWidth;
			int centerY = button.HitBox.Center.Y;
			int height = Math.Max(40, (int)size.Y + 16);
			var bubble = new Rectangle(left, centerY - height / 2, (int)size.X + 56, height);
			var background = new Color(48, 57, 110, 245);
			Utils.DrawInvBG(sb, bubble, background);
			var pixel = TextureAssets.MagicPixel.Value;
			var border = new Color(155, 175, 230);
			for (int i = 0; i < pointerWidth; i++)
			{
				int halfHeight = i * 3 / 4;
				sb.Draw(pixel, new Rectangle(tipX + i, centerY - halfHeight, 1, halfHeight * 2 + 1), border);
				if (halfHeight > 1)
				{
					sb.Draw(pixel, new Rectangle(tipX + i, centerY - halfHeight + 2, 1, halfHeight * 2 - 3), background);
				}
			}

			var icon = ModAsset.OpenQuest.Value;
			float scale = 24f / Math.Max(icon.Width, icon.Height);
			sb.Draw(icon, new Vector2(left + 24, centerY), null, Color.White, 0f, icon.Size() / 2, scale, SpriteEffects.None, 0f);
			Utils.DrawBorderString(sb, text, new Vector2(left + 44, centerY), Color.White, 1f, 0f, 0.5f);
		}
	}
}
