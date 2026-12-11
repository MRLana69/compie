using System.Collections;
using UnityEngine;

namespace SYBO.Subway
{
	public class FlyingEventCoinsListener : FlyingSpriteListener
	{
		[SerializeField]
		private float _hideDelayTs;

		[SerializeField]
		private EventCoinsMiniBar _eventCoinsMiniBar;

		[SerializeField]
		private bool _initMiniBar;

		private Coroutine _hideEventCoinsCoroutine;

		private int _numOperations;

		protected void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		private void InitEventCoins()
		{
		}

		public override void HandleOperationAdded(FlyingSpriteOperation operation)
		{
		}

		public override void HandleOperationCompleted(FlyingSpriteOperation operation)
		{
		}

		private IEnumerator HideEventCoinsCounter()
		{
			return null;
		}
	}
}
