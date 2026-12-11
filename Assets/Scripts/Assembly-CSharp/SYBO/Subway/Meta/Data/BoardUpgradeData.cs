using System;
using System.Runtime.Serialization;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class BoardUpgradeData : ISkinData
	{
		[Required]
		[DataMember]
		public string ID;

		[DataMember]
		public BoardVariationData Variation;

		public string UnlockProduct => null;

		public string SkinId => null;

		public string SkinProductId => null;
	}
}
