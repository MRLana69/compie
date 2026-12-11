using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.RunnerCore.BuildingBlocks
{
	public class TapLaunchPad : MonoBehaviour, IJumpCurve
	{
		[SerializeField]
		private CharacterTrigger _trigger;

		[SerializeField]
		private float _minDuration;

		[SerializeField]
		private Vector3 _characterPlacement;

		[SerializeField]
		private float _targetSpeed;

		[SerializeField]
		private float _endOffsetY;

		[SerializeField]
		private float _height;

		private float _timer;

		private CharacterMotor _motor;

		public float Speed => 0f;

		public float Height => 0f;

		public float EndOffsetY => 0f;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void SyboInput_OnSingleTap()
		{
		}

		private void Trigger_OnCharacterEnter(CharacterMotor motor)
		{
		}

		private bool ProcessInputOverride(CharacterMotor motor, GestureInputType dir)
		{
			return false;
		}

		private void Update()
		{
		}
	}
}
