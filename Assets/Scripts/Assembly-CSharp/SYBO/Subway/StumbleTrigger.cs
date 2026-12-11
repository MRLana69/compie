using SYBO.RunnerCore.Character;
using SYBO.RunnerCore.Entities;
using UnityEngine;

namespace SYBO.Subway
{
	public class StumbleTrigger : MonoBehaviour
	{
		[SerializeField]
		private CharacterTrigger _trigger;

		[SerializeField]
		private DeathCauseType _deathCauseType;

		[SerializeField]
		private EntityType _entityType;

		private void Awake()
		{
		}

		private void Trigger_OnCharacterEnter(CharacterMotor motor)
		{
		}
	}
}
