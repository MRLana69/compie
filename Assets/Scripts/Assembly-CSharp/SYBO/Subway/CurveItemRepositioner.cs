using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class CurveItemRepositioner : MonoBehaviour
	{
		[SerializeField]
		private EventChannel _speedChangeEventChannel;

		private CurveSpawner _curveSpawner;

		private float _t;

		public void Initialize(CurveSpawner curveSpawner, float t)
		{
		}

		private void SpeedChanged()
		{
		}

		private void OnDisable()
		{
		}
	}
}
