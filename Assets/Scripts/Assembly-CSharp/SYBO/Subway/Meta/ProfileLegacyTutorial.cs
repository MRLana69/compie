using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyTutorial
	{
		[DataMember]
		public bool RunTutorialCompleted;

		[DataMember]
		public DateTime TutorialCompletionTime;

		[DataMember]
		public bool HoverboardAllowed;

		[DataMember]
		public bool FinalHoverboardNudgeShown;
	}
}
