using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	[CreateAssetMenu]
	public class StringVariable : EventVariable
	{
		[Serializable]
		public class OnChangedEvent : UnityEvent<string>
		{
		}

		protected string _value;

		public OnChangedEvent OnChanged;

		public string Value
		{
			get
			{
				return null;
			}
			set
			{
			}
		}
	}
}
