namespace SYBO.Common.Utilities.Flags
{
	public static class FlagsHelper
	{
		public static bool IsSet<T>(T flags, T flag) where T : struct
		{
			return false;
		}

		public static void Set<T>(ref T flags, T flag) where T : struct
		{
		}

		public static void SetEverything<T>(ref T flags) where T : struct
		{
		}

		public static void SetNothing<T>(ref T flags) where T : struct
		{
		}

		public static void Unset<T>(ref T flags, T flag) where T : struct
		{
		}
	}
}
