using System;
using SYBO.Components.Json;
using SYBO.Components.JsonValidator;
using SYBO.Subway.UI;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TooltipEntry
	{
		[Required]
		public string Id;

		public int Cooldown;

		[EnumAsString]
		[Required]
		public TooltipIdentifier Identifier;

		[Required]
		[EnumAsString]
		public TooltipLocation Location;

		[Required]
		[EnumAsString]
		public TooltipArrowAnchor Anchor;

		public string Locale;

		public RequirementsCollection Requirements;
	}
}
