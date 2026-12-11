using System;
using System.Runtime.Serialization;
using SYBO.Subway.Analytics;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class MissionEntry
	{
		[DataMember]
		public int Goal;

		[DataMember]
		public int ClaimedProgress;

		[DataMember]
		public int Progress;

		[DataMember]
		public bool Completed;

		public MissionTarget Target;

		public MissionCondition Condition;

		public MissionCompletion CompletionType;

		public SharedFeaturePlacementType ClaimPlacementType;

		public int Index;

		public bool Claimed => false;

		public bool CompletedAndClaimed => false;

		public float GetNormalizedProgress(int progress)
		{
			return 0f;
		}

		public MissionEntry Clone()
		{
			return null;
		}

		public void Merge(MissionEntry other)
		{
		}
	}
}
