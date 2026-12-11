using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class SerializedDateTime
	{
		[SerializeField]
		private int _day;

		[SerializeField]
		private int _month;

		[SerializeField]
		private int _year;

		[SerializeField]
		private int _hour;

		[SerializeField]
		private int _minute;

		[SerializeField]
		private int _second;

		public int Day => 0;

		public int Month => 0;

		public int Year => 0;

		public int Hour => 0;

		public int Minute => 0;

		public int Second => 0;

		public SerializedDateTime(DateTime dateTime)
		{
		}

		public static explicit operator DateTime(SerializedDateTime serializedDateTime)
		{
			return default;
		}

		public static explicit operator SerializedDateTime(DateTime dateTime)
		{
			return null;
		}
	}
}
