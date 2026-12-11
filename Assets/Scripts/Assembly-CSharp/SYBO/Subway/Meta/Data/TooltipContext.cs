using System;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class TooltipContext
	{
		public string Id;

		public int MaxTooltipsPerSession;

		public TooltipEntry[] Entries;
	}
}
