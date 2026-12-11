using System;
using System.Security.Cryptography.X509Certificates;
using JetBrains.Annotations;

namespace Kiloo.Common.HTTP
{
	[Obsolete]
	public static class TrustedRoots
	{
		private static X509Certificate2Collection _trusted;

		public static void Init()
		{
		}

		public static bool VerifyTrust(X509Certificate2 certificate)
		{
			return false;
		}

		[NotNull]
		private static X509Certificate2Collection LoadTrusted()
		{
			return null;
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
