using System.Collections.Generic;
using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class CameraZoneDetector : MonoBehaviour
	{
		private List<CameraZone> _activeZones;

		public bool InActiveZone => false;

		public float GetMaxCameraHeight()
		{
			return 0f;
		}

		public bool StopsCamera()
		{
			return false;
		}

		private void OnTriggerEnter(Collider other)
		{
		}

		private void OnTriggerExit(Collider other)
		{
		}

		public void RemoveZone(CameraZone zone)
		{
		}
	}
}
