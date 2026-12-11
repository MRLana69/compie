using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	[CreateAssetMenu]
	public class BoolVariable : EventVariable
	{
		[Serializable]
		public class OnChangedEvent : UnityEvent<bool>
		{
		}

		protected bool _value;

		public OnChangedEvent OnChanged;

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

		public void Raise(bool value)
		{
		}
	}
}
