using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Common
{
	[Serializable]
	public class EventChannelReference
	{
		[SerializeField]
		private UnityEvent _constant;

		[SerializeField]
		private EventChannel _channel;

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
}
