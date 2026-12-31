using Everglow.Commons.Modules;
using MonoMod.Cil;

namespace Everglow.Food;

internal class FoodSystem : EverglowModule
{
	public override string Name => "Food";

	public override void Load()
	{
		On_Player.UpdateStarvingState += Player_UpdateStarvingState;
		if (!Main.dedServ)
		{
			IL_Player.ItemCheck_Inner += HookItemBuff;
			IL_Player.QuickBuff += HookQuickBuff;
			On_Player.QuickBuff += QuickBuff;
		}
	}

	private static void HookItemBuff(ILContext il)
	{
		var cursor = new ILCursor(il);
		int item = -1;
		// 用随后的 ApplyItemTime 定位普通使用分支并取得实际物品，避开耗魔分支的 AddBuff。
		if (!cursor.TryGotoNext(
			i => i.MatchCall<Player>(nameof(Player.AddBuff)),
			i => i.MatchLdarg(0),
			i => i.MatchLdloc(out item),
			i => i.MatchLdcR4(1f),
			i => i.MatchLdloca(out _),
			i => i.MatchInitobj(typeof(bool?)),
			i => i.MatchLdloc(out _),
			i => i.MatchCall<Player>(nameof(Player.ApplyItemTime))))
		{
			throw new InvalidOperationException("Food: expected Player.AddBuff followed by Player.ApplyItemTime in Player.ItemCheck_Inner.");
		}

		EmitFoodEffectAfterAddBuff(cursor, item);
	}

	private static void HookQuickBuff(ILContext il)
	{
		var cursor = new ILCursor(il);
		int item = -1;
		int matches = 0;
		// 快捷增益先选最佳食物，再遍历背包和虚空袋。两处都从随后的消耗判断取得实际物品。
		while (cursor.TryGotoNext(
			i => i.MatchCall<Player>(nameof(Player.AddBuff)),
			i => i.MatchLdloc(out item),
			i => i.MatchLdfld<Item>(nameof(Item.consumable))))
		{
			EmitFoodEffectAfterAddBuff(cursor, item);
			matches++;
		}
		if (matches != 2)
		{
			throw new InvalidOperationException($"Food: expected two item AddBuff calls in Player.QuickBuff, found {matches}.");
		}
	}

	private static void EmitFoodEffectAfterAddBuff(ILCursor cursor, int item)
	{
		// 只在实际调用 AddBuff 后结算，跳过 AddBuff 的分支仍跳到原来的下一条指令。
		cursor.Index++;
		cursor.EmitLdarg(0);
		cursor.EmitLdloc(item);
		cursor.EmitDelegate<Action<Player, Item>>(ApplyFoodEffect);
	}

	private static void QuickBuff(On_Player.orig_QuickBuff orig, Player player)
	{
		var foodPlayer = player.GetModPlayer<FoodModPlayer>();
		foodPlayer.UsingQuickBuff = true;
		try
		{
			orig(player);
		}
		finally
		{
			foodPlayer.UsingQuickBuff = false;
			foodPlayer.AteDuringQuickBuff = false;
		}
	}

	private static void ApplyFoodEffect(Player player, Item item)
	{
		if (player.whoAmI != Main.myPlayer || Main.dedServ)
		{
			return;
		}

		player.GetModPlayer<FoodModPlayer>().TryApplyFoodEffect(item);
	}

	private void Player_UpdateStarvingState(Terraria.On_Player.orig_UpdateStarvingState orig, Player self, bool withEmote)
	{
		orig(self, false);
	}
}
