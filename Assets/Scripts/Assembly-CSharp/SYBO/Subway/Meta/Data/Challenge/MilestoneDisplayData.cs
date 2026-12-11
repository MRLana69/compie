using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class MilestoneDisplayData
	{
		public const string DefaultMilestoneGroupId = "default";

		[DataMember]
		public string TitleTextKey;

		[DataMember]
		public string ImageId;

		[DataMember]
		public string GroupId;

		[DataMember]
		public string DropdownTextKey;

		public string SchemaId { get; set; }

		public Type SchemaType { get; set; }
	}
}
