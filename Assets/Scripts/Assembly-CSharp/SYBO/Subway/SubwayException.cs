using System;

namespace SYBO.Subway
{
	public class SubwayException : Exception
	{
		private const string CustomMessageFormat = "{0}\n Inner exception:{1}";

		private string _customStackTrace;

		public override string StackTrace => null;

		public SubwayException(Exception e)
		{
		}

		public SubwayException(string message)
		{
		}

		public SubwayException(string message, Exception e)
		{
		}

		private string GetCurrentStackTrace()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}
	}
}
