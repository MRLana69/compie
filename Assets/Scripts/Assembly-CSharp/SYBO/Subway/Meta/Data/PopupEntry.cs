using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class PopupEntry
	{
		[Required]
		[EnumAsString]
		public PopupType Type;

		public string ViewConfig;

		public bool RuntimeGroup;

		public float PopupIntervalMinutes;

		public int SessionCap;

		public int DailyCap;

		public int TotalCap;

		public RequirementsCollection Requirements;

		public PopupPlacement Placement { get; set; }
	}
}
