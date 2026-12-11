using System.Collections;
using UnityEngine;

namespace UI.Generic
{
	public class TimeSpinner : MonoBehaviour
	{
		private enum SpinState
		{
			Zero = 0,
			Three = 1,
			Six = 2,
			Nine = 3,
			Twelve = 4,
			Fifteen = 5,
			Eighteen = 6,
			TwentyOne = 7
		}

		[SerializeField]
		private bool _animate;

		private UISprite _sprite;

		private Coroutine _cachedCoroutine;

		private bool _coroutineRunning;

		private SpinState _currentState;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void Animate(bool animateNow)
		{
		}

		private IEnumerator Animate()
		{
			return null;
		}

		private IEnumerator AdvanceToTarget(float target, float duration)
		{
			return null;
		}
	}
}
