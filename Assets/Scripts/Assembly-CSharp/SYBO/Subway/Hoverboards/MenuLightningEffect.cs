using System.Collections;
using UnityEngine;

namespace SYBO.Subway.Hoverboards
{
	public class MenuLightningEffect : MonoBehaviour
	{
		[SerializeField]
		private float _duration;

		[SerializeField]
		private float _minDelay;

		[SerializeField]
		private float _maxDelay;

		private float _currentDelay;

		private GameObject[] _children;

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private IEnumerator DelayedDisable()
		{
			return null;
		}
	}
}
