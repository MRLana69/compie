using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class MapCity
	{
		public CityData MapCityData;

		public string ID => null;

		public bool IsOwned => false;

		public bool IsPermanentlyOwned { get; set; }

		public bool IsTemporarilyOwned { get; set; }
	}
}
