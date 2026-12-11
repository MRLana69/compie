using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class TreadmillPad : MonoBehaviour
	{
		[SerializeField]
		private CharacterTrigger _trigger;

		[SerializeField]
		private float _exitSpeed;

		[SerializeField]
		private Vector3 _treadmillCenter;

		private void Awake()
		{
		}

		private void Trigger_OnCharacterEnter(CharacterMotor motor)
		{
		}
	}
}
