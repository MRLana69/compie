using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TryItemPoolEntry : IWeightedElement
	{
		[Required]
		public string ReferenceProductId;

		[Required]
		public string ProductId;

		public int _Weight;

		public int Weight => 0;
	}
}
