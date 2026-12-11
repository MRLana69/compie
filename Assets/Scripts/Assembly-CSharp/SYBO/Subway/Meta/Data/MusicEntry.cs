using System;
using SYBO.Common;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class MusicEntry
	{
		[IgnoreIfDefault]
		public string Key;

		public string Name;

		public bool Active;
	}
}
