using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	[CreateAssetMenu]
	public class FloatVariable : EventVariable
	{
		[Serializable]
		public class OnChangedEvent : UnityEvent<float>
		{
		}

		protected float _value;

		public OnChangedEvent OnChanged;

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
	}
}
