using System.Reflection;
using Everglow.Yggdrasil.YggdrasilTown.NPCs.KingJellyBall;
using Mono.Cecil;
using Terraria;
using Terraria.DataStructures;

namespace Everglow.UnitTests.Modules.Yggdrasil;

[TestClass]
[DoNotParallelize]
public class KingJellyBallReflectionTests
{
	[TestInitialize]
	public void Initialize() => Program.SavePath = string.Empty;

	[TestMethod]
	public void InstalledDrawOrderLeavesTheBossOutOfTheNpcSnapshot()
	{
		// 只读取安装版 tML 的绘制顺序。升级后若缓存批次移动，应重新检查取样时机。
		using var module = ModuleDefinition.ReadModule(typeof(Main).Assembly.Location);
		var main = module.GetType(typeof(Main).FullName);
		void CheckOrder(string method, params string[] stages)
		{
			var body = main.Methods.Single(m => m.Name == method).Body;
			var members = body.Instructions.Select(i => i.Operand).OfType<MemberReference>()
				.Where(m => m.DeclaringType?.FullName == main.FullName).Select(m => m.Name).ToList();
			int last = -1;
			foreach (var stage in stages)
			{
				last = members.IndexOf(stage, last + 1);
				Assert.IsTrue(last >= 0, $"Check the reflection capture point in {method} at {stage}.");
			}
		}

		CheckOrder("DoDraw_WallsTilesNPCs", "CacheNPCDraws", "DoDraw_WallsAndBlacks", "DrawWoF",
			"DrawPlayers_BehindNPCs", "DoDraw_DrawNPCsOverTiles");
		CheckOrder("DoDraw_DrawNPCsOverTiles", "DrawNPCs", nameof(Main.DrawCacheNPCProjectiles), "DrawCachedNPCs");
		CheckOrder("DoDraw", "DoDraw_WallsTilesNPCs", "DrawProjectiles", "DrawPlayers_AfterProjectiles", "DrawItems");
	}

	[TestMethod]
	public void OnlyTheForegroundBodyIsAddedToTheWorldSnapshot()
	{
		var method = typeof(KingJellyBall_ReflectionPipeline).GetMethod("IsForegroundPlayer", BindingFlags.NonPublic | BindingFlags.Static)!;
		var player = new Player { active = true };
		var info = new PlayerDrawSet { drawPlayer = player };
		bool Include() => (bool)method.Invoke(null, [info])!;

		Assert.IsTrue(Include());
		info.headOnlyRender = true;
		Assert.IsFalse(Include());
		info.headOnlyRender = false;
		info.shadow = 0.5f;
		Assert.IsFalse(Include());
		info.shadow = 0f;
		player.sitting.isSitting = true;
		Assert.IsFalse(Include());
		player.sitting.isSitting = false;
		player.sleeping.isSleeping = true;
		Assert.IsFalse(Include());
		player.sleeping.isSleeping = false;
		player.active = false;
		Assert.IsFalse(Include());
	}
}
