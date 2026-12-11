using System;

namespace SYBO.Common
{
	[Serializable]
	public struct IntReference
	{
		public int Constant;

		public IntVariable Variable;

		public int Value
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static implicit operator int(IntReference i)
		{
			return 0;
		}
	}
}
