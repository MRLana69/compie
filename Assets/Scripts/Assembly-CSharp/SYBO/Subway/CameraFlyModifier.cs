using SYBO.RunnerCore.Character;
using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraFlyModifier : CameraModifier
	{
		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		[SerializeField]
		private AnimationCurve _yPositionOffset;

		[SerializeField]
		private AnimationCurve _zPositionOffset;

		[SerializeField]
		private AnimationCurve _yFocusOffset;

		public override bool Apply(CameraContext context)
		{
			return false;
		}

		private bool ApplyFlying(CameraContext context, FlyingState flyingState)
		{
			return false;
		}

		private bool ApplyFalling(CameraContext context)
		{
			return false;
		}
	}
}
