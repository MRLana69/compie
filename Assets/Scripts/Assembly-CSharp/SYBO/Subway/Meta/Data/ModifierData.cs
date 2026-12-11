using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class ModifierData
	{
		[Required]
		[DataMember]
		public string ID;

		[Required]
		[DataMember]
		[EnumAsString]
		public ModifierType ModifierType;

		[EnumAsString]
		[DataMember]
		[Required]
		public ModifierSubType ModifierSubType;

		[DataMember]
		[Required]
		public float Value;
	}
}
