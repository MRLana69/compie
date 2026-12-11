using UnityEngine;

namespace SYBO.RunnerCore.Character
{
	public class SpeedTrigger : MonoBehaviour
	{
		[SerializeField]
		private CharacterTrigger _trigger;

		[SerializeField]
		private float _additiveAmount;

		[SerializeField]
		private float _multiplerAmount;

		private void Awake()
		{
		}

		private void Trigger_OnCharacterEnter(CharacterMotor motor)
		{
		}
	}
}
