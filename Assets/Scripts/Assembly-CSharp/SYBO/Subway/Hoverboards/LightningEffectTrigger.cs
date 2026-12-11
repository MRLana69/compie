using System.Collections;
using UnityEngine;

namespace SYBO.Subway.Hoverboards
{
	public class LightningEffectTrigger : MonoBehaviour
	{
		private const float InAirThreshold = 0.1f;

		[SerializeField]
		private float _duration;

		[SerializeField]
		private Vector3 _direction;

		private CharacterController _characterController;

		private float _inAirTime;

		private GameObject[] _children;

		private void Awake()
		{
		}

		private void LateUpdate()
		{
		}

		private IEnumerator DelayedDisable()
		{
			return null;
		}
	}
}
