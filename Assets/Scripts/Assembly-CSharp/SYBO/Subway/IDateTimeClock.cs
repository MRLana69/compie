using System;

namespace SYBO.Subway
{
	public interface IDateTimeClock
	{
		DateTime Now { get; }

		bool Compare(IDateTimeClock other);
	}
}
