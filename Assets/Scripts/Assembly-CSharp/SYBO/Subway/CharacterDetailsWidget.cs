using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterDetailsWidget : SkinnableItemDetailsWidget
	{
		[SerializeField]
		private MenuCharacter _characterModel;

		[SerializeField]
		private GameObject _facebookBanner;

		[SerializeField]
		private GameObject _firstIAPBanner;

		private AvailableCharacter _characterMetaData;

		public override ISkinnableItem Item
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		protected override TemporaryMultiplierType MultiplierType => TemporaryMultiplierType.Default;

		protected override string ProductGroupId => null;

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void CleanupLoadedItem()
		{
		}

		protected override void LoadAndShowItem()
		{
		}

		private void OnOutfitsLoadingDone()
		{
		}

		private void OnOutfitsLoadingFailed()
		{
		}

		protected override void BuildSkinButton(NonConsumableItemSkinButton skinButton, int index)
		{
		}

		protected override void HandleSkinButtonSelected(NonConsumableItemSkinButton skinButton)
		{
		}

		private void HandleCharacterAdded(CharacterOutfitIdentifier outfitIdentifier, RewardOrigin origin)
		{
		}

		private void RefreshCharacterModel()
		{
		}

		private void SetCharacterActive(bool active)
		{
		}

		protected override void UpdateActionButton(string skinId)
		{
		}

		protected override string GetCurrentEventId()
		{
			return null;
		}

		protected override string GetLocalizedItemName()
		{
			return null;
		}

		protected override string GetLocalizedSkinName()
		{
			return null;
		}

		protected override int GetCrewMultiplierForItem()
		{
			return 0;
		}
	}
}
