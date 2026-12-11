using System;
using System.Runtime.Serialization;
using SYBO.Components.Json;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class BoardVariationData
	{
		[EnumAsString]
		[DataMember]
		public HoverboardPowerType PowerType;

		[DataMember]
		public string UnlockProduct;

		[DataMember]
		public string ReferenceId;

		[DataMember]
		public string OverrideIcon;

		[DataMember]
		public string IconForegroundColor;

		[DataMember]
		public string IconBackgroundColor;

		[DataMember]
		public string Name;

		[DataMember]
		public string CustomPowerEffectId;

		public bool HasIconVisualOverride => false;
	}
}
