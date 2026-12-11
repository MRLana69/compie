using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class PopupSeenInfo
	{
		[DataMember]
		public DateTime LastSeenTime;

		[DataMember]
		public int TotalTimesSeen;

		[DataMember]
		public int DailyTimesSeen;

		[NonSerialized]
		public int SessionTimesSeen;

		public void CheckIfNeedsDailyReset(DateTime time)
		{
		}

		public void SetSeenAt(DateTime time)
		{
		}

		public override string ToString()
		{
			return null;
		}
	}
}
