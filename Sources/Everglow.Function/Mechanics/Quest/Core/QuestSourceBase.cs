namespace Everglow.Commons.Mechanics.Quest.Core;

public abstract class QuestSourceBase
{
	public sealed class SystemQuestSource : QuestSourceBase
	{
		public override Texture2D Texture => ModAsset.SystemQuestIcon.Value;

		public override string Name => QuestText.Get("Sources.SystemSource");
	}

	public static readonly QuestSourceBase Default = new SystemQuestSource();

	public abstract Texture2D Texture { get; }

	public virtual Texture2D SubSourceFrame => null;

	public abstract string Name { get; }

	public override bool Equals(object obj) => obj.GetType() == GetType();

	public override int GetHashCode() => GetType().GetHashCode();
}
