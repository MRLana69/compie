using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class SpeedPad : MonoBehaviour
	{
		[SerializeField]
		private float _speed;

		public float Additive => 0f;

		private void Awake()
		{
		}

		private void Reset()
		{
		}

		private void CharacterTrigger_OnCharacterEnter(CharacterMotor motor)
		{
		}
	}
}
