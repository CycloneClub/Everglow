using Everglow.Food.FoodUtilities;

namespace Everglow.Food;

public class FoodInfo
{
	public int Satiety
	{
		get;
		set;
	}

	public int BuffType
	{
		get;
		set;
	}

	public FoodDuration BuffTime
	{
		get;
		set;
	}

	public string Name
	{
		get;
		set;
	}
}

public class DrinkInfo
{
	public bool IsShortDuration => BuffTime.TotalFrames <= FoodUtils.GetFrames(0, 1, 0, 0);

	public bool Thirsty
	{
		get;
		set;
	}

	public int BuffType
	{
		get;
		set;
	}

	public FoodDuration BuffTime
	{
		get;
		set;
	}

	public string Name
	{
		get;
		set;
	}
}
