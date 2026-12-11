using DG.Tweening;
using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterRotationController : MonoBehaviour
	{
		private const float DefaultLaneChangeDuration = 0.23f;

		private const float RotationAngle = 45f;

		[SerializeField]
		private CharacterMotor _motor;

		[SerializeField]
		private CharacterMotorEvents _events;

		[SerializeField]
		private CharacterMotorAbilities _abilities;

		[SerializeField]
		private Ease _ease;

		private Tweener _tweener;

		private Transform _characterRoot;

		private Transform CharacterRoot => null;

		private void Awake()
		{
		}

		private void OnLaneChangeStarted(int laneOffset)
		{
		}
	}
}
