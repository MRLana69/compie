using System.Collections;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class EventDespawner : AutoDespawner
	{
		[SerializeField]
		private EventChannel _eventChannel;

		[SerializeField]
		private float _delay;

		private bool _eventTriggered;

		public void Init()
		{
		}

		private void HandleOnEventTriggered()
		{
		}

		private void OnDestroy()
		{
		}

		private IEnumerator SetTriggered()
		{
			return null;
		}

		public override bool ShouldDespawn()
		{
			return false;
		}
	}
}
