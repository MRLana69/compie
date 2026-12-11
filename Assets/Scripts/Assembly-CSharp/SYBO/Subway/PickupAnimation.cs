using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class PickupAnimation : MonoBehaviour
	{
		[SerializeField]
		private float _curvEvaluationSpeed;

		[SerializeField]
		private AnimationCurve _curve;

		[SerializeField]
		private Transform _graphics;

		[SerializeField]
		private EventChannel _coinPickupEvent;

		private float _evalTime;

		private Vector3 _targetScale;

		private Vector3 _randomRotaton;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void Update()
		{
		}

		private void StartAnimation()
		{
		}

		private void PlayAnimation()
		{
		}
	}
}
