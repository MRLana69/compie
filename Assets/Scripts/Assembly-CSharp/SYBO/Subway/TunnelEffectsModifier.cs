using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class TunnelEffectsModifier : MonoBehaviour
	{
		[SerializeField]
		private EventChannel _enterEvent;

		[SerializeField]
		private EventChannel _exitEvent;

		public void OnEnterTunnel()
		{
		}

		public void OnExitTunnel()
		{
		}
	}
}
