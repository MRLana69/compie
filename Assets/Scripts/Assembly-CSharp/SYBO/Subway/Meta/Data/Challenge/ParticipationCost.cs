using System;
using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class ParticipationCost
	{
		[IgnoreIfDefault]
		[DataMember]
		public float Duration;

		[Required]
		[DataMember]
		[IgnoreIfDefault]
		[ProductCostValidator]
		public Currency Cost;

		public bool IsFreeAccess()
		{
			return false;
		}
	}
}
