using System.Collections;
using UnityEngine;

namespace UI.Generic
{
	public class UIScaleAnimation : MonoBehaviour
	{
		private const float COMPLETION_THRESHOLD = 0.01f;

		[SerializeField]
		private float _duration;

		[SerializeField]
		private Vector2 _scaleRange;

		[SerializeField]
		private float _fadeFrom;

		[SerializeField]
		private float _fadeTo;

		[SerializeField]
		private float _restPeriod;

		[SerializeField]
		private float _spawnRate;

		[SerializeField]
		private int _spawnAmount;

		private UISprite _originalSprite;

		private UISprite[] _sprites;

		private float[] _spawnTimes;

		private float _timer;

		private Vector3 _startScale;

		private Vector3 _endScale;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void RestartAnimation()
		{
		}

		private void ResetAllSprites()
		{
		}

		private void Update()
		{
		}

		private IEnumerator WaitForSecondsAndRestart(float restPeriod)
		{
			return null;
		}
	}
}
