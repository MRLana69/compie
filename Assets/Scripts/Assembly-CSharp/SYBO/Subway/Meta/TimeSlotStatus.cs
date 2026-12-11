using System;

namespace SYBO.Subway.Meta
{
	public struct TimeSlotStatus
	{
		public static readonly TimeSlotStatus NotHappening;

		public bool Happening { get; }

		public int Occurrence { get; }

		public DateTime StartTime { get; }

		public DateTime EndTime { get; }

		public TimeSlotStatus(int occurrence, DateTime startTime, DateTime endTime, bool happening)
		{
			Happening = false;
			Occurrence = 0;
			StartTime = default;
			EndTime = default;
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
}
