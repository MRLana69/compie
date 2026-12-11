using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TemporaryMultiplierData
	{
		[Required]
		[EnumAsString]
		[DataMember]
		public TemporaryMultiplierType Type;

		[Required]
		[DataMember]
		public string Id;

		[Required]
		[DataMember]
		public int Value;
	}
}
