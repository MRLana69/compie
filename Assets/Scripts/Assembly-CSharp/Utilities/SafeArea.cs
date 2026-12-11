namespace Utilities
{
	public static class SafeArea
	{
		private static int _offsetTop;

		private static int _offsetBottom;

		private static bool _isRestricted;

		private static bool _hasCheckedOnce;

		public static bool PortraitUpsideDownIsAllowed;

		public static int OFFSET_TOP => 0;

		public static int OFFSET_BOTTOM => 0;

		public static bool IsRestricted => false;

		public static bool deviceUsesStatusBar => false;

		private static bool CheckForSafeAreaRestrictions()
		{
			return false;
		}

		private static void SetOffsets(out bool restrictionsWereDetected, bool isAndroid = false)
		{
			restrictionsWereDetected = default;
		}

		private static void VerifyHasAssignedOffsets()
		{
		}
	}
}
