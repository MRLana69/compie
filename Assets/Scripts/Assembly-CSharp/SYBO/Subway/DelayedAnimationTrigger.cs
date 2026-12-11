using System;
using System.Collections;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class DelayedAnimationTrigger : MonoBehaviour
	{
		[Serializable]
		private class DelayedTriggerInfo
		{
			[SerializeField]
			private float _delay;

			[SerializeField]
			private string _triggerName;

			public IEnumerator WaitAndTrigger(Animator animator)
			{
				return null;
			}
		}

		[SerializeField]
		private EventChannel _eventTrigger;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private DelayedTriggerInfo[] _triggers;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void DelayedTrigger()
		{
		}
	}
}
