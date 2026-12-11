using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class AgeGroupsData
	{
		[Required]
		public MinimumAgeData DataConsentAge;

		[Required]
		public MinimumAgeData SocialProviderUsageAge;

		public int GetDataConsentAge(string country)
		{
			return 0;
		}
	}
}
