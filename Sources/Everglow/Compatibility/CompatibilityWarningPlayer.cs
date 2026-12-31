using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace Everglow.Compatibility;

public sealed class CompatibilityWarningPlayer : ModPlayer
{
	public override void OnEnterWorld()
	{
		if (!Main.dedServ && Player.whoAmI == Main.myPlayer && ModLoader.HasMod("InnoVault"))
		{
			Main.NewText(Language.GetTextValue("Mods.Everglow.Common.Message.InnoVaultWarning"), 255, 180, 60);
		}
	}
}
