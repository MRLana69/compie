namespace Kiloo.Common.HTTP.Internal
{
	internal class Util
	{
		public const string EOL = "\r\n";

		public static int ConvertTimeoutToMilliseconds(float seconds)
		{
			return 0;
		}

		public static bool IsTextContentType(Headers headers)
		{
			return false;
		}

		public static bool IsPrintable(byte[] bytes, int maxScan = 256)
		{
			return false;
		}

		public static string ContentAsString(byte[] bytes, Headers headers, int maxChars = int.MaxValue)
		{
			return null;
		}

		public static string ContentAsString(byte[] bytes, Headers headers, int maxChars, out int totalCharCount)
		{
			totalCharCount = default;
			return null;
		}

		public static string ContentAsHex(byte[] bytes, Headers headers, int bytesPerLine, int maxLines = 0)
		{
			return null;
		}

		public static string PrintableContent(byte[] bytes, Headers headers, int maxChars, int maxHexLines)
		{
			return null;
		}

		public static byte[] UnZip(byte[] data)
		{
			return null;
		}

		public static ResponseCategory GetResponseCategory(int status)
		{
			return ResponseCategory.Unknown;
		}
	}
}
