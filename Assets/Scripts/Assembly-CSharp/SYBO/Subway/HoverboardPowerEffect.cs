using System.Collections;
using SYBO.Common;
using SYBO.RunnerCore.Powers;
using UnityEngine;

namespace SYBO.Subway
{
	public class HoverboardPowerEffect : PowerEffect
	{
		[SerializeField]
		private EventChannel _reviveEvent;

		[SerializeField]
		private FloatVariable _cooldownVariable;

		private bool _finished;

		private ReviveSystem _reviveSystem;

		private MainCharacterSystem _characterSystem;

		private void Awake()
		{
		}

		public override void OnActivated()
		{
		}

		private void Update()
		{
		}

		private void HandleRevive()
		{
		}

		private IEnumerator WaitAndJump()
		{
			return null;
		}

		public override void OnDeactivated()
		{
		}
	}
}
