using UnityEngine;

namespace SYBO.Components.AnimationEvents
{
	public class AnimationComponentAdapter
	{
		public AnimationComponentAdapterEvent TimeCurrentChanged;

		public static float TickDeltaTime;

		private Behaviour _behaviour;

		private bool _isAnimationBehaviour;

		private AnimationClip _animationClip;

		private bool _shouldBePlaying;

		private float _timeCurrentPrevious;

		private bool _isLooped;

		private AnimationEventsHandler _animationEventsHandler;

		public AnimationClip AnimationClip
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool HasAnimationClip => false;

		public float TimeCurrent
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float TimeCurrentMax => 0f;

		public bool IsLegacySupportedByModel => false;

		public bool IsLegacyAnimationClip => false;

		public bool IsHumanMotion => false;

		public bool AreCompatibleModelAndAnimationClip => false;

		public bool IsLooped
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool IsPlaying => false;

		public void Initialize(Behaviour behaviour)
		{
		}

		public bool IsReady()
		{
			return false;
		}

		private void ChangeTimeCurrentBy(float deltaTime)
		{
		}

		public void Play()
		{
		}

		public void Stop()
		{
		}

		public void Tick(float deltaTime)
		{
		}
	}
}
