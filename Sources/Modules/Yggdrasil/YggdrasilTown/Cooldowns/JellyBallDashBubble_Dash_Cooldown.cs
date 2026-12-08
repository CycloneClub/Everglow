using Everglow.Commons.Mechanics.Cooldown;

namespace Everglow.Yggdrasil.YggdrasilTown.Cooldowns;

public class JellyBallDashBubble_Dash_Cooldown : CooldownBase
{
	public static new string ID => nameof(JellyBallDashBubble_Dash_Cooldown);

	public override string TypeID => ID;

	public override Texture2D Texture => ModAsset.JellyBallDashCooling.Value;

	public override bool EnableCutShader => true;
}
