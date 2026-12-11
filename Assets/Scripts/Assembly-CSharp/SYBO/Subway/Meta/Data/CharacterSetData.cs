using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CharacterSetData
	{
		[JsonKey]
		[DataMember]
		public string ID;

		[DataMember]
		public string[] Characters;
	}
}
