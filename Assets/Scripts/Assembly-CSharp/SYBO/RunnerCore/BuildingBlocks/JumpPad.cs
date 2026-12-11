using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class JumpPad : MonoBehaviour, IJumpCurve
	{
		[SerializeField]
		private float _targetSpeed;

		[SerializeField]
		private float _endOffsetY;

		[SerializeField]
		private float _height;

		public float Speed => 0f;

		public float Height => 0f;

		public float EndOffsetY => 0f;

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
