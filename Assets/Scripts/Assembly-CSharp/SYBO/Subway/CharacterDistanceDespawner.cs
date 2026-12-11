using SYBO.Common;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterDistanceDespawner : AutoDespawner
	{
		[SerializeField]
		private EventChannel _gameEndedRun;

		private float _despawnDistance;

		private CharacterMotor _character;

		private bool _listeningToEvents;

		public void Init(CharacterMotor character, float despawnDistance)
		{
		}

		public override bool ShouldDespawn()
		{
			return false;
		}

		public override void DespawnAll()
		{
		}

		private void HandleOnWorldReset(float amount)
		{
		}
	}
}
