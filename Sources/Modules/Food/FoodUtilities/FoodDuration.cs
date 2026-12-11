using Newtonsoft.Json;
using Terraria.Localization;

namespace Everglow.Food.FoodUtilities;

public class FoodDuration
{
	public double TotalSeconds
	{
		get
		{
			return TotalFrames / (double)FramesPerSecond;
		}
	}

	public double TotalMinutes
	{
		get
		{
			return TotalFrames / (double)FramesPerMinute;
		}
	}

	public double TotalHours
	{
		get
		{
			return TotalFrames / (double)FramesPerHour;
		}
	}

	public int TotalFrames
	{
		get
		{
			return ((hours * 60 + minutes) * 60 + seconds) * 60 + frames;
		}
	}

	[JsonProperty(PropertyName = "Hours")]
	private int hours;
	[JsonProperty(PropertyName = "Minutes")]
	private int minutes;
	[JsonProperty(PropertyName = "Seconds")]
	private int seconds;
	[JsonProperty(PropertyName = "Frames")]
	private int frames;

	private const int FramesPerSecond = 60;
	private const int FramesPerMinute = 3600;
	private const int FramesPerHour = 216000;

	public FoodDuration(int hours, int minutes, int seconds, int frames)
	{
		this.hours = hours;
		this.minutes = minutes;
		this.seconds = seconds;
		this.frames = frames;

		Normalize();
	}

	public FoodDuration(int minutes, int seconds, int frames)
		: this(0, minutes, seconds, frames)
	{
	}

	public FoodDuration(int seconds, int frames)
		: this(0, 0, seconds, frames)
	{
	}

	public FoodDuration(int frames)
		: this(0, 0, 0, frames)
	{
	}

	private void Normalize()
	{
		int carry = frames / 60;
		frames %= 60;

		seconds += carry;
		carry = seconds / 60;
		seconds %= 60;

		minutes += carry;
		carry = minutes / 60;
		minutes %= 60;

		hours += carry;
	}

	public string ToBuffTimeString()
	{
		double remainingSeconds = Math.Round(seconds + frames / (double)FramesPerSecond, 2);
		if (hours == 0 && minutes == 0)
		{
			return Language.GetTextValue("CommonItemTooltip.SecondDuration", remainingSeconds);
		}

		if (hours == 0 && remainingSeconds == 0)
		{
			return Language.GetTextValue("CommonItemTooltip.MinuteDuration", minutes);
		}

		var parts = new List<string>(3);
		if (hours != 0)
		{
			parts.Add(hours + Language.GetTextValue("Misc.ShortHours"));
		}

		if (minutes != 0)
		{
			parts.Add(minutes + Language.GetTextValue("Misc.ShortMinutes"));
		}

		if (remainingSeconds != 0)
		{
			parts.Add(remainingSeconds + Language.GetTextValue("Misc.ShortSeconds"));
		}

		return Language.GetTextValue("Mods.Everglow.Common.Duration", string.Join(" ", parts));
	}
}
