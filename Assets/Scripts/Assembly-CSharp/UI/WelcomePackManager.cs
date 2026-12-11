using System;
using Info;
using UnityEngine;

namespace UI
{
	public class WelcomePackManager
	{
		private const int WELCOME_PACK_DAYS_ACTIVE = 3;

		private const int WELCOME_PACK_ACTIVE_FROM_VERSION = 1890;

		public static string welcomePackInAppID => null;

		public static TimeSpan welcomePackTimeLeft => default;

		public static bool IsWelcomeBoardActive(Boards.BoardId boardId)
		{
			return false;
		}

		public static bool IsWelcomePackActive()
		{
			return false;
		}

		private static int ParseFirstInstalledVersion()
		{
			return 0;
		}

		private static string GetFirstInstalledVersion()
		{
			return null;
		}

		private static void UpdateSetWelcomePackStartTime()
		{
		}

		public static void ResetWelcomePack()
		{
		}

		private static void Log(string msg, UnityEngine.Object context = null)
		{
		}
	}
}
