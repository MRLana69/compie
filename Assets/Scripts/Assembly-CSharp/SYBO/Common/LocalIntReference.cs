using System;
using UnityEngine;

namespace SYBO.Common
{
	[Serializable]
	public class LocalIntReference
	{
		[SerializeField]
		private IntVariable _variable;

		private IntVariable _instance;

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

		public void Initialize(GameObject root)
		{
		}
	}
}
