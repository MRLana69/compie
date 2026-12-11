using SYBO.Ads.Conditionals;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class ReviveWithAdsConditional : ClientCappingConditional
	{
		[SerializeField]
		private IntVariable _reviveWithAdsCount;

		public override bool IsPlacementCapped()
		{
			return false;
		}
	}
}
