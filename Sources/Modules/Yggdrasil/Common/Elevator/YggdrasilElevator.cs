using Everglow.Commons.Templates.Furniture.Elevator;

namespace Everglow.Yggdrasil.Common.Elevator;

public class YggdrasilElevator : ElevatorBase
{
	public override Color MapColor => new Color(122, 91, 79);

	public override void SetDefaults()
	{
		base.SetDefaults();
		LightSourceRelativePos = new Vector2(10, -57);
	}
}
