using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	[SelectionBase]
	public class Snappable : MonoBehaviour
	{
		public bool SnapX;

		public bool SnapY;

		public bool SnapZ;

		public bool HalfSnapZ;

		public bool HalfSnapY;

		public static Vector3 Snap(Vector3 p, bool snapX = true, bool snapY = true, bool snapZ = true, bool halfSnapZ = false, bool halfSnapY = false)
		{
			return default;
		}
	}
}
