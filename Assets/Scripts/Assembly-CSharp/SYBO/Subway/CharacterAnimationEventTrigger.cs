using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterAnimationEventTrigger : BaseAnimationEventTrigger
	{
		[Serializable]
		public class AnimationClipEventInfo : ICopiable
		{
			public AnimationClip Clip;

			public float MinimumTriggerWeight;

			public CharacterAnimationEventInfo[] Events;

			public bool TriggerOnExit;

			private CharacterAnimationEventInfo _nextEvent;

			private float _lastTriggeredEventTime;

			private CharacterAnimationEventInfo[] _runtimeEvents;

			private bool _debug;

			public void Initialize(bool debug)
			{
			}

			public void Cleanup()
			{
			}

			public void Reset(float stateTime)
			{
			}

			public void Update(float stateTime, ICharacterAnimationEventListener listener, float weight = 1f, bool isStateExit = false)
			{
			}

			public CharacterAnimationEventInfo GetNextEvent()
			{
				return null;
			}

			public void CopyFrom(object other)
			{
			}
		}

		[Serializable]
		public class CharacterAnimationEventInfo : AnimatorTimeEventInfo, IComparable<CharacterAnimationEventInfo>
		{
			public CharacterAnimationEventType EventType;

			public int CompareTo(CharacterAnimationEventInfo other)
			{
				return 0;
			}
		}

		private static readonly List<AnimatorClipInfo> _animationClipInfoData;

		[SerializeField]
		private string _state;

		[SerializeField]
		private AnimationClipEventInfo[] _eventsByClip;

		private AnimationClipEventInfo[] _defaultEventsByClip;

		public void Initialize()
		{
		}

		public void ResetToDefaultEvents()
		{
		}

		public void OverrideEvents(CharacterAnimatorStateEvents stateEvents)
		{
		}

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
		}

		public AnimationClipEventInfo GetClipEvents(AnimationClip clip)
		{
			return null;
		}
	}
}
