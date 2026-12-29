using Everglow.Commons.Mechanics.Quest.WorldSide.Abstractions;
using Everglow.Example.Quest;

namespace Everglow.Commons.Mechanics.Quest.WorldSide.Tests;

public class TestQuestTime : ExampleWorldQuest
{
	public override void Initialize()
	{
		Objectives.Add(new TestQuestTimeObjective().WithTimeLimit(600));
	}

	public class TestQuestTimeObjective : WorldObjectiveBase
	{
		public override bool CheckCompletion() => false;

		public override string GetObjectiveText() => string.Empty;
	}
}
