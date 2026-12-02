using Everglow.Commons.Mechanics.Quest.Presentation.Icons;
using Everglow.Commons.Mechanics.Quest.WorldSide.Abstractions;

namespace Everglow.Yggdrasil.YggdrasilTown.Quests.Request;

public abstract class YggdrasilRequestQuestBase : WorldQuestBase
{
	protected abstract Texture2D PortraitTexture { get; }

	public override QuestIconBase QuestIcon => TextureQuestIcon.Create(PortraitTexture);
}
