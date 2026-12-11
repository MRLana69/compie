using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class CloudSyncModel : ModelBase
	{
		public const string DefaultValue = "default_cloud_sync_value";

		public const string FilePath = "cloud_sync.json";

		[DataMember]
		public string LastSync;

		public override string Identifier => null;

		public override string FileName => null;

		public void SetLastSync(string hash)
		{
		}
	}
}
