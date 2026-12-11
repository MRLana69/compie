using System;

namespace SYBO.Subway
{
	internal class CrashlyticsActionWrapper
	{
		public DateTime Date;

		public Exception Exception;

		public string Log;

		public (string, string) Key;
	}
}
