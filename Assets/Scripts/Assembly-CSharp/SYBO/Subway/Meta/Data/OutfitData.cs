using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class OutfitData : ISkinData
	{
		[DataMember]
		[Required]
		public string ID;

		[DataMember]
		public string ReferenceId;

		[DataMember]
		public string UnlockProduct;

		[DataMember]
		public string IconForegroundColor;

		[DataMember]
		public string IconBackgroundColor;

		public string SkinId => null;

		public string SkinProductId => null;
	}
}
