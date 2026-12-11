using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraGroundedModifier : CameraModifier
	{
		[SerializeField]
		private MainCharacterSystem _mainCharacterSystem;

		public override bool Apply(CameraContext context)
		{
			return false;
		}
	}
}
