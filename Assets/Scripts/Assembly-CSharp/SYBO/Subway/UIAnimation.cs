using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace SYBO.Subway
{
	public class UIAnimation : MonoBehaviour
	{
		[SerializeField]
		private bool _debug;

		[CompilerGenerated]
		private Action m_OnPlayStarted;

		[CompilerGenerated]
		private Action m_OnPlayStopped;

		private bool _initialized;

		private float _elapsedTime;

		private Animation _animation;

		private AnimationState _currentState;

		private Action _currentCompletionHandler;

		public bool Paused { get; private set; }

		public bool Playing { get; private set; }

		public event Action OnPlayStarted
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

		public event Action OnPlayStopped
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

		private void OnEnable()
		{
		}

		public void Update()
		{
		}

		private void Initialize(bool fromStart = false)
		{
		}

		public void Rewind()
		{
		}

		public void Play(string animationName = null, Action completionHandler = null)
		{
		}

		public void Stop()
		{
		}

		public void SetPause(bool pause)
		{
		}

		public float GetAnimationLength()
		{
			return 0f;
		}
	}
}
