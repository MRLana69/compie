using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	[Serializable]
	public class StringsToEventChannels
	{
		[SerializeField]
		private List<string> _ids;

		[SerializeField]
		private List<EventChannel> _eventChannels;

		public void AddBinding()
		{
		}

		public void RemoveBindingAtIndex(int index)
		{
		}

		public void ClearBindings()
		{
		}

		public EventChannel GetEventChannel(string id)
		{
			return null;
		}

		public bool TryInvokeEvent(string id)
		{
			return false;
		}
	}
}
