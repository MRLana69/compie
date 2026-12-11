using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	public class GateController : MonoBehaviour, ICameraEnvironment
	{
		[SerializeField]
		private Collider _collider;

		[SerializeField]
		private AnimationCurve _cameraOffset;

		private CharacterMotor _characterMotor;

		private CameraEnvironmentModifier _environmentModifier;

		private Bounds _bounds;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void OnCharacterEnter(CharacterMotor motor)
		{
		}

		public void OnCharacterExit(CharacterMotor motor)
		{
		}

		public bool Apply(CameraContext context)
		{
			return false;
		}
	}
}
