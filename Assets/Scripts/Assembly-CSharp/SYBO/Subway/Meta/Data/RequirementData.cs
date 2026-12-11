using System.Runtime.Serialization;
using SYBO.Common;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class RequirementData
	{
		[Required]
		[DataMember]
		[EnumAsString]
		public RequirementType Type;

		[EnumAsString]
		[DataMember]
		public RequirementOperation Operation;

		[DataMember]
		[IgnoreIfDefault]
		public string Value;

		[DataMember]
		[IgnoreIfDefault]
		public JsonDict Meta;
	}
}
