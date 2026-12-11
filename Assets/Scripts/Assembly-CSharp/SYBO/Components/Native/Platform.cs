using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Native
{
	public class Platform
	{
		private static AndroidJavaClass _nativePlugin;

		private static Dictionary<int, string> _APIToPlatform;

		private static AndroidJavaClass NativePlugin => null;

		private static Dictionary<int, string> APIToPlatform => null;

		public static string GetPlatformVersion()
		{
			return null;
		}

		private static string _GetPlatformVersion()
		{
			return null;
		}

		private static string StringCleaner(string stringToClean)
		{
			return null;
		}
	}
}
