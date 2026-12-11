using System;
using SYBO.Components.Settings;

namespace SYBO.Components.Logging
{
	[Serializable]
	public class LogFTPSettings
	{
		public bool StoreLogsWithFtp;

		[DebugSetting]
		public string StoreLogsFtpUri;

		public int FtpBuffers;

		[DebugSetting]
		public string Username;

		[DebugSetting]
		public string Password;
	}
}
