using SYBO.Components.Json;

namespace SYBO.Components.JsonValidator
{
	[ValidatableData]
	[FailOnAdditionalProperties]
	public class ExternalReferenceExampleDataModel
	{
		[JsonSerializeKeyOnly]
		[Required]
		public ReferencedClass DudeReference;

		public string[] ManyStrings;
	}
}
