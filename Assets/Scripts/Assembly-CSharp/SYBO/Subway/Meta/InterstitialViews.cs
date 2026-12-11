using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class InterstitialViews
	{
		[DataMember]
		public int DailyShowCount;

		public int SessionShowCount;

		[DataMember]
		public DateTime LastTimeShown;

		public void Reset()
		{
		}

		public void ShowNow(DateTime nowTime)
		{
		}
	}
}
