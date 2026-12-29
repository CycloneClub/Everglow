using Everglow.Commons.Mechanics.Quest.PlayerSide.Structure;

namespace Everglow.Commons.Mechanics.Quest.PlayerSide.Abstractions;

/// <summary>
/// 任务基类
/// </summary>
/// <remarks>
/// NOTE: 继承后必须保证存在一个无参构造函数
/// </remarks>
public abstract partial class PlayerQuestBase : ITagCompoundEntity
{
	/// <summary>
	/// 任务计时器存储键
	/// </summary>
	public const string TimeSaveKey = "QuestTime";

	/// <summary>
	/// 任务奖励物品来源
	/// </summary>
	public const string RewardItemsSourceContext = "Everglow.QuestSystem";

	protected PlayerQuestBase()
	{
		Objectives = new PlayerObjectiveContainer(this);
		HintClues = [];
		RewardItems = [];
		Time = 0;
	}

	/// <summary>任务构造完成后，在首次加入管理器或读取存档前初始化。</summary>
	public virtual void Initialize()
	{
	}
}
