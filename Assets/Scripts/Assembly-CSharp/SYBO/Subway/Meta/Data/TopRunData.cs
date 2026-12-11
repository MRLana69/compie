using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class TopRunData
	{
		[Required]
		public int UpdateFrequency;

		[Required]
		public string[] Countries;

		[Required]
		public TopRunRulesData Rules;
	}
}
