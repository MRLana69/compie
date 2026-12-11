using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	[CreateAssetMenu]
	public class IntVariable : EventVariable
	{
		[Serializable]
		public class OnChangedEvent : UnityEvent<int>
		{
		}

		protected int _value;

		public OnChangedEvent OnChanged;

		public int Delta { get; private set; }

		public virtual int Value
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public static implicit operator int(IntVariable i)
		{
			return 0;
		}
	}
}
