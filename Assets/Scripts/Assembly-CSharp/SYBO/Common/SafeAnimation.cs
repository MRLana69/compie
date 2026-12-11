using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Common
{
	public class SafeAnimation
	{
		public class SafeAnimationEventEventArgs : EventArgs
		{
			private string _message;

			public string Message => null;

			public SafeAnimationEventEventArgs(string message)
			{
			}
		}

		private bool _loggingEnabled;

		private Animation _animation;

		[CompilerGenerated]
		private EventHandler<SafeAnimationEventEventArgs> m_OnSafeAnimationEvent;

		public Animation Animation
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event EventHandler<SafeAnimationEventEventArgs> OnSafeAnimationEvent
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

		public SafeAnimation(Animation animation, bool loggingEnabled)
		{
		}

		public void DebugLog(string methodName, object message = null)
		{
		}

		public void SetSpeed(string animationClipName, float speed)
		{
		}

		public void SetSpeed(AnimationState animationState, float speed)
		{
		}

		public void SetRotation(Quaternion rotation)
		{
		}

		public void SetLocalRotation(Quaternion rotation)
		{
		}

		public bool HasAnimationClip(string animationClipName)
		{
			return false;
		}

		public AnimationClip GetAnimationClip(string animationClipName)
		{
			return null;
		}

		public AnimationState GetAnimationState(string animationStateName)
		{
			return null;
		}

		public bool HasAnimationState(string animationStateName)
		{
			return false;
		}

		public void AddClip(AnimationClip animationClip, string newName)
		{
		}

		public void CrossFadeQueued(string animationName)
		{
		}

		public void CrossFadeQueued(string animationName, float fadeLength)
		{
		}

		public void CrossFade(string animationName)
		{
		}

		public void TryAddAnimationEvent(Animation animationInstance, string animationName, AnimationEvent animationEvent)
		{
		}

		public void CrossFade(string animationName, float fadeLength)
		{
		}

		public void SetEnabled(string animationName, bool isEnabled)
		{
		}

		public void Stop()
		{
		}

		public void PlayQueued(string animationName)
		{
		}

		public void Play(string animationName)
		{
		}

		public void Play()
		{
		}

		public bool IsPlaying(string animationName)
		{
			return false;
		}

		public bool HasAnimation()
		{
			return false;
		}

		private void RaiseOnSafeAnimationEvent(string methodName, object message = null)
		{
		}
	}
}
