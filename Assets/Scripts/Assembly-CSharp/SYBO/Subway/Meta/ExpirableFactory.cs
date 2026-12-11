namespace SYBO.Subway.Meta
{
	public static class ExpirableFactory
	{
		public static ExpirableValue<T> From<T>(T value, ExpirationType expType, long expValue)
		{
			return null;
		}

		public static ExpirableValue<T> Copy<T>(ExpirableValue<T> source)
		{
			return null;
		}

		public static ExpirableValue<T> Permanent<T>(T data)
		{
			return null;
		}

		public static ExpirableValue<T> Time<T>(T data, long endTimeUTC)
		{
			return null;
		}

		public static ExpirableValue<T> Runs<T>(T data, int runCount)
		{
			return null;
		}
	}
}
