using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraPogoModifier : CameraModifier
	{
		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private AnimationCurve _yPositionOffset;

		[SerializeField]
		private AnimationCurve _yFocusOffset;

		private CustomJumpingState _jumpState;

		private Vector3 _originalPosition;

		public override bool Apply(CameraContext context)
		{
			return false;
		}

		private bool ApplyJumping(CameraContext context, CustomJumpingState jumpState)
		{
			return false;
		}

		private bool ApplyFalling(CameraContext context)
		{
			return false;
		}
	}
}
