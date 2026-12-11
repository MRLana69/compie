using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TopRunRulesData
	{
		[Required]
		public TopRunBracketData[] Brackets;
	}
}
