using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class LootTableOverride
	{
		[DataMember]
		public string LootTableId;

		[DataMember]
		public LootTableEntryData[] ToOverride;

		[DataMember]
		public LootTableEntryData[] ToOverrideWith;
	}
}
