using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	public class MutatorData
	{
		[DataMember]
		[Required]
		public string ID;

		[DataMember]
		[EnumAsString]
		[Required]
		public MutatorKind MutatorKind;

		[DataMember]
		public JsonDict MutatorSettings;
	}
}
