using System.Globalization;

namespace TopRun
{
	public static class TopRunMaintenance
	{
		private static readonly CultureInfo _datetimeCultureinfo;

		public static bool IsActive()
		{
			return false;
		}

		public static void GetMessage(out string line1, out string line2, out string line3)
		{
			line1 = null;
			line2 = null;
			line3 = null;
		}
	}
}
