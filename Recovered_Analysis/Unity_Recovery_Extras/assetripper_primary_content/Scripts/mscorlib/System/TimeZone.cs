namespace System;

[Serializable]
public abstract class TimeZone
{
	[NonSerialized]
	private static object tz_lock;
}
