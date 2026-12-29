using Everglow.Commons.Mechanics.Quest.Core;
using Everglow.Commons.Mechanics.Quest.WorldSide.Structure;
using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Terraria.ModLoader.IO;
using Terraria.Localization;

namespace Everglow.Commons.Mechanics.Quest.WorldSide.Abstractions;

public abstract class WorldObjectiveBase : IDeltaSyncObjective
{
	private const string TimerElapsedTimeSaveKey = "TimerElapsedTime";

	public WorldObjectiveBase()
	{
	}

	public event Action<WorldObjectiveBase> OnRewardRequested;

	public bool Completed { get; private set; }

	public QuestTimer Timer { get; private set; }

	public bool IsTimedOut => Timer?.IsExpired == true;

	public bool IsRetriable { get; private set; }

	internal bool CanProgress => !Completed && !IsTimedOut;

	public int ObjectiveID { get; set; }

	public string LocalizationKey { get; set; } = string.Empty;

	public string Description => GetText("Description");

	public virtual float Progress { get; } = 1f;

	/// <summary>
	/// Objective rewards, different from <see cref="WorldQuestBase.RewardItems"/>
	/// </summary>
	public List<Item> RewardItems { get; } = [];

	public bool RewardClaimed { get; private set; } = false;

	public virtual bool NeedDeltaSync { get; protected set; } = false;

	/// <summary>
	/// Adds reward items and returns this objective for fluent configuration.
	/// </summary>
	public WorldObjectiveBase WithRewards(params Item[] rewards)
	{
		RewardItems.AddRange(rewards);
		return this;
	}

	public WorldObjectiveBase WithTimeLimit(int timeLimit, bool retriable = true)
	{
		Timer = new QuestTimer(timeLimit);
		IsRetriable = retriable;
		return this;
	}

	public abstract bool CheckCompletion();

	/// <summary>
	/// Invoked by <see cref="WorldObjectiveContainer.Add(WorldObjectiveBase)"/>.
	/// <para/>Override this hook to perform objective-specific initialization.
	/// </summary>
	public virtual void OnInitialize()
	{
	}

	/// <summary>
	/// Update inside the objective
	/// </summary>
	public virtual void Update()
	{
	}

	/// <summary>
	/// Complete the objective.
	/// </summary>
	public virtual void Complete()
	{
		if (Completed)
		{
			return;
		}

		Completed = true;
		if (RewardClaimed)
		{
			return;
		}
		if (RewardItems.Count == 0)
		{
			RewardClaimed = true;
			return;
		}

		// 客户端的进度推演不能自行发奖；只响应服务端奖励包。
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			return;
		}

		RewardClaimed = true;
		if (Main.netMode == NetmodeID.SinglePlayer)
		{
			GiveRewards(Main.LocalPlayer);
		}
		else if (Main.netMode == NetmodeID.Server)
		{
			OnRewardRequested?.Invoke(this);
		}
	}

	public void GiveRewards(Player player)
	{
		foreach (var item in RewardItems)
		{
			player.QuickSpawnItem(player.GetSource_Misc(WorldQuestBase.RewardItemsSourceContext), item, item.stack);
		}
	}

	public virtual void ResetProgress()
	{
		RewardClaimed = false;
		Completed = false;
		Timer?.Reset();
	}

	public virtual void Activate(WorldQuestBase sourceQuest)
	{
	}

	public virtual void Deactivate()
	{
	}

	public virtual IEnumerable<QuestIconBase> GetObjectiveIcons() => [];

	public string GetText(string field)
	{
		string key = LocalizationKey + "." + field;
		return Language.Exists(key) ? Language.GetTextValue(key) : string.Empty;
	}

	public virtual string GetObjectiveText() => GetText("ObjectiveText");

	public virtual void LoadData(TagCompound tag)
	{
		if (Timer is not null)
		{
			int elapsedTime = tag.TryGet<int>(TimerElapsedTimeSaveKey, out var storedElapsedTime)
				? storedElapsedTime
				: 0;
			Timer.RestoreElapsedTime(elapsedTime);
		}

		if (tag.TryGet<bool>(nameof(Completed), out var completed))
		{
			Completed = completed;
		}

		if (tag.TryGet<bool>(nameof(RewardClaimed), out var hasGiven))
		{
			RewardClaimed = hasGiven;
		}
	}

	public virtual void SaveData(TagCompound tag)
	{
		if (Timer is not null)
		{
			tag.Add(TimerElapsedTimeSaveKey, Timer.ElapsedTime);
		}

		tag.Add(nameof(Completed), Completed);
		tag.Add(nameof(RewardClaimed), RewardClaimed);
	}

	public virtual void NetSend(BinaryWriter writer)
	{
		writer.Write(Completed);
		writer.Write(RewardClaimed);
		if (Timer is not null)
		{
			writer.Write(Timer.ElapsedTime);
		}
	}

	public virtual void NetReceive(BinaryReader reader)
	{
		Completed = reader.ReadBoolean();
		RewardClaimed = reader.ReadBoolean();
		if (Timer is not null)
		{
			Timer.RestoreElapsedTime(reader.ReadInt32());
		}
	}

	public virtual void SendDelta(BinaryWriter bw)
	{
	}

	public virtual void ReceiveDelta(BinaryReader br)
	{
	}

	public virtual void SendMain(BinaryWriter bw)
	{
	}

	public virtual void ReceiveMain(BinaryReader br)
	{
	}
}
