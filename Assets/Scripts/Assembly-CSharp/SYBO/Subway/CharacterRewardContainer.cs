using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterRewardContainer : ModularRewardContainer
	{
		[SerializeField]
		private OutfitVisualMode _characterVisualMode;

		[SerializeField]
		private CharacterRenderImage _characterRenderImage;

		[SerializeField]
		private AddedMultiplierWidget _multiplierWidget;

		private CharacterOutfitIdentifier _characterIdentifier;

		public override void Cleanup()
		{
		}

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		private string ShowCharacterNameInternal()
		{
			return null;
		}
	}
}
