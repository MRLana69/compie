using System;

namespace SYBO.Common
{
	[Serializable]
	public struct FloatReference
	{
		public float Constant;

		public FloatVariable Variable;

		public float Value
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public static implicit operator float(FloatReference i)
		{
			return 0f;
		}
	}
}
