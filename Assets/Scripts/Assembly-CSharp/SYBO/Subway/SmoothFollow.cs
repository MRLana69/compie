using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class SmoothFollow : MonoBehaviour
	{
		[SerializeField]
		private Transform _defaultTarget;

		[SerializeField]
		private ToggleFloat _smoothPosX;

		[SerializeField]
		private ToggleFloat _smoothPosY;

		[SerializeField]
		private ToggleFloat _smoothPosZ;

		[SerializeField]
		private Vector3 _positionOffset;

		[SerializeField]
		private ToggleFloat _smoothRotX;

		[SerializeField]
		private ToggleFloat _smoothRotY;

		[SerializeField]
		private ToggleFloat _smoothRotZ;

		[SerializeField]
		private Vector3 _rotationOffset;

		private float _posSmoothVelocity;

		private float _rotSmoothVelocity;

		private Vector3 _baseRotation;

		public Transform Target { get; set; }

		private void Awake()
		{
		}

		private void Update()
		{
		}

		private float SmoothPosition(float currentPos, float targetPos, float smoothTime)
		{
			return 0f;
		}

		private float SmoothRotation(float currentRot, float targetRot, float smoothTime)
		{
			return 0f;
		}

		public void FastForward()
		{
		}
	}
}
