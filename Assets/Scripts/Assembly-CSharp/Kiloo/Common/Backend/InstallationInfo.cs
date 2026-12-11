using JetBrains.Annotations;
using Kiloo.Common.Utility;

namespace Kiloo.Common.Backend
{
	public class InstallationInfo : IInstallationInfo
	{
		private class InstallationInfoModel
		{
			public string id;
		}

		public const string STORAGE_KEY = ".installationInfo";

		private readonly IStorage _storage;

		private readonly string _deviceId;

		private InstallationInfoModel _info;

		public string id => null;

		public InstallationInfo([NotNull] IStorage storage, [NotNull] string deviceId)
		{
		}

		[NotNull]
		private InstallationInfoModel GetInfo()
		{
			return null;
		}

		public static void DeleteInfo()
		{
		}
	}
}
