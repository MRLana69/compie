using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	[CreateAssetMenu]
	public class EventChannel : EventChannelBase
	{
		[SerializeField]
		private bool _outputEventRaised;

		private UnityEvent _onTriggered;

		public void Raise()
		{
		}

		public void AddListener(UnityAction listener)
		{
		}

		public void RemoveListener(UnityAction listener)
		{
		}
	}
	public abstract class EventChannel<T> : EventChannelBase
	{
		[SerializeField]
		private bool _outputEventRaised;

		[CompilerGenerated]
		private Action<T> m_OnTriggered;

		private event Action<T> OnTriggered
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public void Raise(T args)
		{
		}

		public void AddListener(Action<T> listener)
		{
		}

		public void RemoveListener(Action<T> listener)
		{
		}

		public void RemoveAllListeners()
		{
		}
	}
}
