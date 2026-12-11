using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CityData
	{
		[JsonKey]
		public string ID;

		[Required]
		public bool IsActive;

		[Required]
		public AngleCoordinatesData AngleCoordinates;

		public string UnlockProductId;

		public ProductData UnlockProduct => null;
	}
}
