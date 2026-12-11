using UnityEngine;

namespace SYBO.Subway
{
	[CreateAssetMenu]
	public class FTUEMissionsItem : FTUEPopupItem
	{
		public override bool ShouldShow()
		{
			return false;
		}
	}
}
