using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class BoardDetailsWidget : SkinnableItemDetailsWidget
	{
		[SerializeField]
		private MenuCharacter _characterModel;

		[SerializeField]
		private TextMeshProLocalized _upgradeNameText;

		[SerializeField]
		private GameObject _upgradeNameGroup;

		private BoardsManager _boardController;

		private AvailableBoard _boardMetaData;

		private BoardVariationData _displayedVariationData;

		private bool _forcePlayAnimationIntro;

		private CharacterOutfitIdentifier _loadedCharacter;

		private bool _characterLoaded;

		private string _lastAddedUpgrade;

		private string _previouslyDisplayedBoardID;

		private string[] _previouslyDisplayedBoardActiveUpgrades;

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

		protected override void Populate()
		{
		}

		protected override void BuildSkinButton(NonConsumableItemSkinButton skinButton, int index)
		{
		}

		public override void Refresh()
		{
		}

		protected override void ShowSkinDetails(string skinId)
		{
		}

		protected override string GetCurrentEventId()
		{
			return null;
		}

		protected override bool ShouldShowSkinName(string skinId)
		{
			return false;
		}

		public override void SetVisible(bool visible)
		{
		}

		public void RefreshUpgradeState(string addedUpgrade)
		{
		}

		private void RefreshBoardModel()
		{
		}

		private void SetCharacterActive(bool active)
		{
		}

		private void HandleCharacterLoaded()
		{
		}

		private void HandleCharacterFailed()
		{
		}

		private void HandleBoardLoaded()
		{
		}

		private void HandleBoardFailed()
		{
		}

		private void SelectAndPlayIntroAnimation()
		{
		}

		protected override void HandleSkinButtonSelected(NonConsumableItemSkinButton skinButton)
		{
		}

		private void HandleBoardUpgradeStateChanged(AvailableBoard board)
		{
		}

		private string GetAddedUpgradeId(AvailableBoard board)
		{
			return null;
		}

		private string CompareUpgradesToPrevious(AvailableBoard board, string previousBoardId)
		{
			return null;
		}

		private string GetLocalizedUpgradeName()
		{
			return null;
		}

		protected override string GetLocalizedSkinName()
		{
			return null;
		}

		protected override string GetLocalizedItemName()
		{
			return null;
		}

		protected override int GetCrewMultiplierForItem()
		{
			return 0;
		}
	}
}
