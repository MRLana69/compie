using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class CoinPickup : Pickup
	{
		[SerializeField]
		private EventChannelBool _pickupAudioEvent;

		[SerializeField]
		private ActivePowerups _activePowerups;

		[SerializeField]
		private EventChannelInt _coinsCollectedEvent;

		[SerializeField]
		private CurveItemRepositioner _curveItemRepositioner;

		public CurveItemRepositioner CurveItemRepositioner => null;

		protected override void OnPickedUp()
		{
		}

		private void NotifyCoinsCollected()
		{
		}
	}
}
