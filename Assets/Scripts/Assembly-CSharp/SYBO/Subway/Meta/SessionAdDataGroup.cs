using System;
using SYBO.Common;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class SessionAdDataGroup
	{
		public string Placement;

		[IgnoreIfDefault]
		public int Impressions;

		[IgnoreIfDefault]
		public int Requested;

		[IgnoreIfDefault]
		public int Visualized;

		public SessionAdDataGroup(string placement)
		{
		}
	}
}
