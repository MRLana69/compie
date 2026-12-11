using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class ProximityTrigger : TriggerBase
	{
		private const float kTriggerWidth = 400f;

		private const float kTriggerHeight = 420f;

		private const float kTriggerDepth = 1f;

		[SerializeField]
		private float _distance;

		private void Awake()
		{
		}

		private Vector3 GetBoxSize()
		{
			return default;
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnDrawGizmosSelected()
		{
		}
	}
}
