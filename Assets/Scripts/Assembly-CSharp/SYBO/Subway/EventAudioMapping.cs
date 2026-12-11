using System;
using SYBO.Common;
using UnityEngine.Events;

namespace SYBO.Subway
{
	[Serializable]
	public class EventAudioMapping
	{
		public EventChannel Event;

		public AudioClipInfo AudioClipInfo;

		public UnityAction Action { get; set; }
	}
}
