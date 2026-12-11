namespace Kiloo.Common.Backend.Authentication
{
	public static class KilooAuthErrorExtensions
	{
		public static KilooAuthError GetKilooAuthError(this Error error)
		{
			return KilooAuthError.Unknown;
		}

		public static int GetErrorCode(this KilooAuthError error)
		{
			return 0;
		}
	}
}
