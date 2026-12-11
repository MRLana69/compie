using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data.Challenge
{
	[Serializable]
	public class MultiplierMapping
	{
		[Required]
		public int ScoreMultiplierMinimum;

		[Required]
		public float RequirementsMultiplier;

		[Required]
		public int MultiplierRounding;
	}
}
