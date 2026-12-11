using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class CurrencyConversionData
	{
		[DataMember]
		public float Max;

		[Required]
		[DataMember]
		public float Steepness;

		[DataMember]
		[Required]
		public float Sheerness;

		public int Convert(double value)
		{
			return 0;
		}

		public int Convert(float value)
		{
			return 0;
		}

		public int Convert(float baseValue, float timeLeftSeconds)
		{
			return 0;
		}
	}
}
