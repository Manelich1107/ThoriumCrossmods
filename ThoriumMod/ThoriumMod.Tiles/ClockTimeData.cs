namespace ThoriumMod.Tiles;

public class ClockTimeData
{
	public int hour;

	public int minute;

	public bool amPm;

	public ClockTimeData(int hour, int minute, bool amPm)
	{
		this.hour = hour;
		this.minute = minute;
		this.amPm = amPm;
	}

	public override string ToString()
	{
		string amPmText = (amPm ? "AM" : "PM");
		return $"{hour}:{minute:00} {amPmText}";
	}
}
