using System;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public struct IntInterval
	{
		[SerializeField]
		private int _start;

		[SerializeField]
		private int _end;

		public int Start => 0;

		public int End => 0;

		public IntInterval(int start, int end)
		{
			_start = 0;
			_end = 0;
		}

		public int GetLength()
		{
			return 0;
		}
	}
}
