using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class RateAppModel : ModelBase
	{
		public const string FilePath = "rate_app.json";

		public const int RunsDelayWhenPostponing = 10;

		[DataMember]
		public int AskAfterRunNumber;

		[DataMember]
		public bool HasRated;

		[DataMember]
		public bool NeverAskForRating;

		public override string Identifier => null;

		public override string FileName => null;

		public bool ShouldAskForRating(int totalRuns)
		{
			return false;
		}

		public void SetHasRated()
		{
		}

		public void SetNeverAskAgain()
		{
		}

		public void SetAskAfterRunNumber(int value)
		{
		}
	}
}
