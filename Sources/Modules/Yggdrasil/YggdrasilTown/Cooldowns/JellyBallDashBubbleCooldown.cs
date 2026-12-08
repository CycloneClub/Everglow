using Everglow.Commons.Mechanics.Cooldown;

namespace Everglow.Yggdrasil.YggdrasilTown.Cooldowns;

public class JellyBallDashBubbleCooldown : CooldownBase
{
	public static new string ID => nameof(JellyBallDashBubbleCooldown);

	public override string TypeID => ID;

	public override Texture2D Texture => ModAsset.JellyBallDashBubbleCooldown.Value;
}
