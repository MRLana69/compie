using System.Collections.Generic;
using System.Globalization;

namespace SYBO.Subway.App
{
	public class AppStorageSpace
	{
		private static string[] Suffixes;

		private const long MinimumStorageSpaceInBytes = 100000000L;

		private const long MbInBytes = 1048576L;

		private Dictionary<string, string> _warningHeadersPerCulture;

		private Dictionary<string, string> _warningBodiesPerCulture;

		private Dictionary<string, string> _warningConfirmLabelPerCulture;

		public long GetAvailableSpaceInBytes()
		{
			return 0L;
		}

		public bool CanWrite(long bytes)
		{
			return false;
		}

		public bool HasMinimumSpace()
		{
			return false;
		}

		public string GetWarningHeader(CultureInfo cultureInfo)
		{
			return null;
		}

		public string GetConfirmLabel(CultureInfo cultureInfo)
		{
			return null;
		}

		public string GetWarningBody(CultureInfo cultureInfo)
		{
			return null;
		}

		private string GetLabel(Dictionary<string, string> dictionary, CultureInfo cultureInfo)
		{
			return null;
		}

		public string GetFormattedAvailableSpace()
		{
			return null;
		}

		public static string GetFormattedBytes(long bytes)
		{
			return null;
		}
	}
}
