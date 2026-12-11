using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class MultiplierOverrideEntry
	{
		[Required]
		public int Index;

		[Required]
		public float ActivationChance;
	}
}
