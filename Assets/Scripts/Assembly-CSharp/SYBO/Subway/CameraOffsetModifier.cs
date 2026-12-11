using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class CameraOffsetModifier : CameraModifier
	{
		private const string MenuName = "OffsetModifier";

		public override bool Apply(CameraContext context)
		{
			return false;
		}
	}
}
