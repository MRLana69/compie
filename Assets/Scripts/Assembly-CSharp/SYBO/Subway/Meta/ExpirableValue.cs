using System;
using SYBO.Common;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ExpirableValue<T>
	{
		public T Value;

		[IgnoreIfDefault]
		public long ExpirationValue;

		[IgnoreIfDefault]
		public ExpirationType ExpirationType;

		public bool IsExpired(long clientUnixTime)
		{
			return false;
		}

		public long RemainingTime(long clientUnixTime)
		{
			return 0L;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
