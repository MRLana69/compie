using SYBO.RunnerCore.BuildingBlocks;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class CameraZone : MonoBehaviour, ICellMirrorable
	{
		[SerializeField]
		private Vector3i _size;

		[SerializeField]
		private float _topOffsetY;

		[SerializeField]
		private bool _stopsCamera;

		public CameraZoneDetector Detector { get; set; }

		int ICellMirrorable.MirrorCellWidth => 0;

		public bool StopsCamera => false;

		public float GetMaxHeight()
		{
			return 0f;
		}

		private void OnDisable()
		{
		}

		private void Reset()
		{
		}

		private void Awake()
		{
		}

		private void OnDrawGizmos()
		{
		}
	}
}
