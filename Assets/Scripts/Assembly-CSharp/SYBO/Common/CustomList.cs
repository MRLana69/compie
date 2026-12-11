using System.Collections.Generic;

namespace SYBO.Common
{
	public class CustomList<T> : List<T>
	{
		private static readonly IReadOnlyList<T> CachedEmpty;

		public static IReadOnlyList<T> Empty()
		{
			return null;
		}
	}
}
