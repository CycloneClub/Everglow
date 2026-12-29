using Everglow.Commons.Physics.MassSpringSystem;
using Microsoft.Xna.Framework;
using Terraria;

namespace Everglow.UnitTests;

[TestClass]
[DoNotParallelize]
public class UnitTest
{
	[TestInitialize]
	public void Initialize()
	{
		// Prevent TypeInitializer throwing exception
		Program.SavePath = string.Empty;
	}

	[TestMethod]
	public void RopeTest()
	{
		var rope = Rope.Create_Fixed_StartAndEnd_WithKnots(
			new Vector2(0, 0),
			new Vector2(10, 0),
			11,
			0.1f, 1f);
		Assert.AreEqual(11, rope.Masses.Length);
		for (int i = 0; i < rope.Masses.Length; i++)
		{
			var mass = rope.Masses[i];
			Assert.AreEqual(i, mass.Position.X);
		}

		var system = new MassSpringContainer();
		system.AddMassSpringMesh(rope);

		var solver = new EulerSolver(10);
		for (int step = 0; step < 60; step++)
		{
			rope.ApplyForce_Gravity_Wind();
			solver.Step(system, 1f);
		}

		Assert.AreEqual(Vector2.Zero, rope.Masses[0].Position);
		Assert.AreEqual(new Vector2(10, 0), rope.Masses[^1].Position);
		Assert.IsTrue(rope.Masses[5].Position.Y > 0);
	}
}
