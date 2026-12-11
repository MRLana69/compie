using System;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class ProfileLegacyRateApp
	{
		[DataMember]
		public int AskAfterRunNumber;

		[DataMember]
		public bool HasRated;

		[DataMember]
		public bool NeverAskForRating;
	}
}
