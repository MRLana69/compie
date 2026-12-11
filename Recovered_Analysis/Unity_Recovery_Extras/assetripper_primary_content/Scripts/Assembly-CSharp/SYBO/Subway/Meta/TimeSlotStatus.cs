using System;

namespace SYBO.Subway.Meta;

public struct TimeSlotStatus
{
	public static readonly TimeSlotStatus NotHappening;

	public bool Happening { get; } = false;

	public int Occurrence { get; } = 0;

	public DateTime StartTime { get; } = default;

	public DateTime EndTime { get; } = default;

	public TimeSlotStatus(int occurrence, DateTime startTime, DateTime endTime, bool happening)
	{
	}

	public bool Equals(TimeSlotStatus status)
	{
		return false;
	}

	public bool Contains(DateTime dateTime)
	{
		return false;
	}
}
