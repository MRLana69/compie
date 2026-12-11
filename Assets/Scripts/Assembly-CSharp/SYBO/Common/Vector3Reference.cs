using System;
using UnityEngine;

namespace SYBO.Common
{
	[Serializable]
	public class Vector3Reference
	{
		public Vector3 Constant;

		public Vector3Variable Variable;

		public Vector3 Value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static implicit operator Vector3(Vector3Reference i)
		{
			return default;
		}
	}
}
