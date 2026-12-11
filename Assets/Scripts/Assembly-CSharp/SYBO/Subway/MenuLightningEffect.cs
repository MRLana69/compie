using UnityEngine;

namespace SYBO.Subway
{
	public class MenuLightningEffect : MonoBehaviour
	{
		private enum State
		{
			None = 0,
			Disabled = 1,
			Enabled = 2
		}

		[SerializeField]
		private float _duration;

		[SerializeField]
		private float _minDelay;

		[SerializeField]
		private float _maxDelay;

		private float _enableDelay;

		private GameObject[] _children;

		private State _currentState;

		private float _stateTime;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private void EnableEffects()
		{
		}

		private void DisableEffects()
		{
		}
	}
}
