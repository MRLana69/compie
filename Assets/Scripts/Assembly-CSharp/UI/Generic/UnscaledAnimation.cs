using System.Collections;
using UnityEngine;

namespace UI.Generic
{
	public class UnscaledAnimation : MonoBehaviour
	{
		[SerializeField]
		private bool _playAutomatically;

		[SerializeField]
		private bool _loop;

		[SerializeField]
		private AnimationClip _clip;

		private IEnumerator _coroutine;

		private Animation _animation;

		public AnimationClip clip
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool playAutomatically
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool loop
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void OnEnable()
		{
		}

		public void OnDisable()
		{
		}

		public void StartAnimating(float initialPercentageSkip = 0f)
		{
		}

		public void StopAnimating()
		{
		}

		private void SetupAnimationIfNeeded()
		{
		}

		private IEnumerator Animation(float initialPercentageSkip = 0f)
		{
			return null;
		}
	}
}
