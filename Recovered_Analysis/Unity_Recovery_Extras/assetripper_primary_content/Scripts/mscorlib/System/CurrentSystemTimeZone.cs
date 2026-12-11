namespace System;

[Serializable]
internal class CurrentSystemTimeZone : TimeZone
{
	private readonly TimeZoneInfo LocalTimeZone;

	internal CurrentSystemTimeZone()
	{
	}

	public static bool GetTimeZoneData(int year, out long[] data, out string[] names, out bool daylight_inverted)
	{
		data = null;
		names = null;
		daylight_inverted = default;
		return false;
	}
}
