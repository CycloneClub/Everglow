using Everglow.Commons.MEAC;
using Everglow.Commons.MEAC.VFX;
using Everglow.Commons.Templates.Weapons;
using Everglow.Commons.Utilities;
using Terraria.DataStructures;

namespace Everglow.Example.Projectiles;

public class ExampleMeleeProjectile : MeleeProj_3D
{
	public override string LocalizationCategory => Everglow.Commons.Utilities.LocalizationUtils.Categories.Examples;

	public override void OnSpawn(IEntitySource source)
	{
		EnableSphereCoordDraw = false;
		SlashColor = new Color(0.5f, 0.4f, 0, 0);
	}

	public override void SetCustomDefaults()
	{
		Projectile.width = 82;
		Projectile.height = 82;
		Projectile.tileCollide = false;
		Projectile.friendly = true;
		Projectile.aiStyle = -1;
		Projectile.timeLeft = 5;
		BaseMeleeSpeed = 2.7;
		BaseDecaySpeed = 0.86;
	}
}
