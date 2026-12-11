using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class CityDataCollection
	{
		[Required]
		public CityData[] CityData;

		[Required]
		public FeatureCityData[] FeaturedCityData;

		public CityData GetById(string id)
		{
			return null;
		}
	}
}
