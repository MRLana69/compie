using System.Collections.Generic;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[ValidatableData]
	public class UserIngameCommunicationData
	{
		[Required]
		public Dictionary<string, TooltipContext> Tooltips;
	}
}
