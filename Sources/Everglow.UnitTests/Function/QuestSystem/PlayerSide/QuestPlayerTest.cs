using System.Reflection;
using Everglow.Commons.Mechanics.Quest.Hooks;
using Everglow.Commons.Mechanics.Quest.PlayerSide;
using Everglow.Commons.Utilities;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace Everglow.UnitTests.Function.QuestSystem;

[TestClass]
[DoNotParallelize]
public class QuestPlayerTest
{
	private PlayerQuestSystem? originalSystem;
	private readonly List<Type> registeredSerializers = [];

	[TestInitialize]
	public void Initialize()
	{
		Terraria.Program.SavePath = string.Empty;
		originalSystem = ContentInstance<PlayerQuestSystem>.Instance;
		var system = new PlayerQuestSystem();
		typeof(PlayerQuestSystem).GetProperty(nameof(PlayerQuestSystem.Manager))!.SetValue(system, new PlayerQuestManager());
		SetSystem(system);
		RegisterSerializer(typeof(bool), new BoolTagSerializer());
		RegisterSerializer(typeof(KeyValuePair<int, int>), new TagCompoundUtils.KeyValuePairSerializer_Int_Int());
	}

	[TestCleanup]
	public void Cleanup()
	{
		SetSystem(originalSystem);
		var serializers = (IDictionary<Type, TagSerializer>)typeof(TagSerializer)
			.GetField("serializers", BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
		foreach (Type type in registeredSerializers)
		{
			serializers.Remove(type);
		}
		registeredSerializers.Clear();
	}

	private void RegisterSerializer(Type type, TagSerializer serializer)
	{
		if (!TagSerializer.TryGetSerializer(type, out _))
		{
			typeof(TagSerializer).GetMethod("AddSerializer", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, [serializer]);
			registeredSerializers.Add(type);
		}
	}

	[TestMethod]
	public void LeavingBeforeFirstDraw_ShowsHintImmediatelyAfterReload()
	{
		var player = EnterWorld(new TagCompound());
		var save = new TagCompound();
		player.SaveData(save);
		var restored = EnterWorld(save);
		Assert.IsTrue(restored.TryShowQuestPanelHint(Terraria.Main.GameUpdateCount));
	}

	[TestMethod]
	[DataRow(0u)]
	[DataRow(900u)]
	public void ShownHint_DoesNotReplayOnReentryOrReloadAndIsPerCharacter(uint ticksBeforeFirstDraw)
	{
		var player = EnterWorld(new TagCompound());
		uint firstVisible = Terraria.Main.GameUpdateCount + ticksBeforeFirstDraw;
		Assert.IsTrue(player.TryShowQuestPanelHint(firstVisible));
		Assert.IsTrue(player.TryShowQuestPanelHint(firstVisible + 599));
		Assert.IsFalse(player.TryShowQuestPanelHint(firstVisible + 600));

		player.OnEnterWorld();
		Assert.IsFalse(player.TryShowQuestPanelHint(firstVisible + 1200));
		var save = new TagCompound();
		player.SaveData(save);
		Assert.IsFalse(EnterWorld(save).TryShowQuestPanelHint(firstVisible + 1200));
		Assert.IsTrue(EnterWorld(new TagCompound()).TryShowQuestPanelHint(firstVisible + 1200));
	}

	private static QuestPlayer EnterWorld(TagCompound save)
	{
		var player = new QuestPlayer();
		player.LoadData(save);
		player.OnEnterWorld();
		return player;
	}

	private static void SetSystem(PlayerQuestSystem? system) =>
		typeof(ContentInstance<PlayerQuestSystem>).GetProperty(nameof(ContentInstance<PlayerQuestSystem>.Instance))!.SetValue(null, system);
}
