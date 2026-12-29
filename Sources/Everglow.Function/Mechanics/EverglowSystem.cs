using MonoMod.Cil;
using SubworldLibrary;

namespace Everglow.Commons.Mechanics;

public sealed class EverglowSystem : ModSystem
{
	public override void Load()
	{
		IL_Main.UpdateTime_SpawnTownNPCs += SkipVanillaResidents;
	}

	public override void Unload()
	{
		IL_Main.UpdateTime_SpawnTownNPCs -= SkipVanillaResidents;
	}

	public override void OnWorldLoad()
	{
		if (SubworldSystem.AnyActive(Mod))
		{
			// 清除上一世界留下的原版入住候选，保留模组居民。
			Array.Clear(Main.townNPCCanSpawn, 0, NPCID.Count);
		}
	}

	private void SkipVanillaResidents(ILContext il)
	{
		// 跳过原版居民和地牢老人的生成分支，保留后续 tML 的模组居民检查。
		var cursor = new ILCursor(il);
		if (!cursor.TryGotoNext(MoveType.After, i =>
			i.MatchLdsfld<WorldGen>(nameof(WorldGen.prioritizedTownNPCType)) && i.Next.MatchBrtrue(out _)))
		{
			throw new InvalidOperationException("Vanilla resident selection was not found in Main.UpdateTime_SpawnTownNPCs.");
		}

		cursor.EmitDelegate<Func<int, bool>>(priority => priority != 0 || SubworldSystem.AnyActive(Mod));
	}
}
