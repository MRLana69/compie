using System.Collections.Generic;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class TeleportExitPad : MonoBehaviour
	{
		[SerializeField]
		private List<TeleporterJumpCurve> _exitCurves;

		private void Awake()
		{
		}

		public TeleporterJumpCurve GetExitCurveOrNull(float currentForwardVelocity, bool forceFirstEntry)
		{
			return null;
		}
	}
}
