using System;

namespace SYBO.Common
{
	[Serializable]
	public struct BoolReference
	{
		public bool Constant;

		public BoolVariable Variable;

		public bool Value
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static implicit operator bool(BoolReference i)
		{
			return false;
		}
	}
}
