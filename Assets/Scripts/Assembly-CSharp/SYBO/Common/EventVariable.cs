using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	public abstract class EventVariable : ScriptableObject
	{
		protected const string AssetMenu = "Common/Variable/";

		protected void Awake()
		{
		}
	}
	public abstract class EventVariable<T> : EventVariable where T : struct
	{
		[Serializable]
		public class OnChangedEvent : UnityEvent<T>
		{
		}

		protected T _value;

		public OnChangedEvent OnChanged;

		public int Delta { get; private set; }

		public T Value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public static implicit operator T(EventVariable<T> i)
		{
			return default;
		}
	}
}
