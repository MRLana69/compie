using System;

namespace SYBO.Common
{
	[Serializable]
	public class ToggleValue<T>
	{
		public bool On;

		public T Value;

		public static explicit operator T(ToggleValue<T> tv)
		{
			return default;
		}
	}
}
