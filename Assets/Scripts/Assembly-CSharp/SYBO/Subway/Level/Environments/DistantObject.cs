using UnityEngine;

namespace SYBO.Subway.Level.Environments
{
	public class DistantObject : MonoBehaviour
	{
		private const int BaseRenderQueueOffset = 10;

		private Vector3 _trueSpawnPosition;

		private float _projectionFactor;

		public void Initialize(Vector3 trueSpawnGamePosition, Vector3 cameraGamePosition, float projectionFactor)
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public void UpdateDistantObject(Vector3 camemarGamePosition)
		{
		}
	}
}
