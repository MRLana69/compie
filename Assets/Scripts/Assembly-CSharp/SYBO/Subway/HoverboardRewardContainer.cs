using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class HoverboardRewardContainer : ModularRewardContainer
	{
		[SerializeField]
		private HoverboardRenderImage _hoverboardRenderImage;

		[SerializeField]
		private AddedMultiplierWidget _multiplierWidget;

		private BoardUpgradeIdentifier _boardIdentifier;

		private BoardVariationData _displayedVariationData;

		public override void Cleanup()
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private string ShowBoardNameInternal()
		{
			return null;
		}
	}
}
