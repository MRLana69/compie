using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class DefaultChallengeHintData
	{
		[Required]
		[DataMember]
		public RunHint HoverboardHint;
	}
}
