using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class TeleporterJumpCurve : MonoBehaviour, IJumpCurve
	{
		[SerializeField]
		private float _characterSpeedCondition;

		[SerializeField]
		private float _targetSpeed;

		[SerializeField]
		private float _endOffsetY;

		[SerializeField]
		private float _height;

		public float CharacterSpeedCondition => 0f;

		public float Speed => 0f;

		public float Height => 0f;

		public float EndOffsetY => 0f;

		public void ForceJump(CharacterMotor motor)
		{
		}
	}
}
