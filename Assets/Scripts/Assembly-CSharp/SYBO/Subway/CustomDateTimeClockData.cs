using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class CustomDateTimeClockData
	{
		[SerializeField]
		private SerializedDateTime _startingDateTime;

		[SerializeField]
		private SerializedDateTime _actualStartingDateTime;

		public DateTime StartingDateTime => default;

		public DateTime ActualStartingDateTime => default;

		public CustomDateTimeClockData(CustomDateTimeClock clock)
		{
		}
	}
}
