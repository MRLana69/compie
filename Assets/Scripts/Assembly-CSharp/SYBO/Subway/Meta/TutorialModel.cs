using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TutorialModel : ModelBase
	{
		public const string FilePath = "tutorial.json";

		[DataMember]
		public bool RunTutorialCompleted;

		[DataMember]
		public DateTime TutorialCompletionTime;

		[DataMember]
		public bool HoverboardAllowed;

		[DataMember]
		public bool FinalHoverboardNudgeShown;

		public override string Identifier => null;

		public override string FileName => null;

		public bool IsRunTutorialCompleted()
		{
			return false;
		}

		public bool IsHoverBoardAllowed()
		{
			return false;
		}

		public bool IsFinalHoverboardNudgeShown()
		{
			return false;
		}

		public DateTime GetTimeAfterTutorial(TimeSpan duration)
		{
			return default;
		}

		public DateTime GetTutorialStartTime()
		{
			return default;
		}

		public DateTime GetTutorialCompletionTime()
		{
			return default;
		}

		public void SkipTutorialOverride(DateTime time)
		{
		}

		public void SetHoverboardAllowed(bool value)
		{
		}

		public void SetFinalHoverboardNudgeShown(bool value)
		{
		}

		public void MarkTutorialAsCompleted(DateTime time)
		{
		}

		public void PlayTutorialOverride(DateTime time)
		{
		}
	}
}
