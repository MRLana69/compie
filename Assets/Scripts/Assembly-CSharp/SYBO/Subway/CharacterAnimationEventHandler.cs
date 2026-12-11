using System;
using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway
{
	[Serializable]
	public class CharacterAnimationEventHandler
	{
		[SerializeField]
		private CharacterAnimationEventType _eventType;

		[SerializeField]
		private UnityEvent _onTriggered;

		public void OnEventTriggered(CharacterAnimationEventType type)
		{
		}
	}
}
