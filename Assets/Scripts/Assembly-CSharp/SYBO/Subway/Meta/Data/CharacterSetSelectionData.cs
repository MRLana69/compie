using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class CharacterSetSelectionData
	{
		[DataMember]
		[Required]
		public string Set;

		[DataMember]
		public int Index;
	}
}
