using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class MissionSetData
	{
		[Required]
		[DataMember]
		public MissionData[] Missions;

		[DataMember]
		public RewardItemData Reward;
	}
}
