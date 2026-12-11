using SYBO.Subway.Meta;
using TMPro;
using UnityEngine;

namespace SYBO.Subway
{
	public class CharacterActionButtonWidget : SkinnableItemActionButton
	{
		private const string UnlockFirstKey = "ui.characters.unlockFirst";

		[SerializeField]
		private PriceDisplay _tokenButtonPrice;

		[SerializeField]
		private TextMeshProUGUI _lockedText;

		[SerializeField]
		private Color _nextUnlockableColor;

		protected override void Awake()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		private void HandleOnCharacterAdded(CharacterOutfitIdentifier characterIdentifier, RewardOrigin origin = RewardOrigin.Default)
		{
		}

		private void HandleSelectedCharacterChanged(CharacterOutfitIdentifier characterIdentifier)
		{
		}

		protected override string GetButtonType()
		{
			return null;
		}

		private void ShowTokenButton()
		{
		}

		private void HandleCurrencyUpdated(Currency currency, int amount, RewardOrigin origin)
		{
		}

		private void ShowLockedOutfitBanner()
		{
		}

		protected override void OnSelectButtonPressed()
		{
		}

		protected override IItemSkinIdentifier GetItemIdentifier()
		{
			return null;
		}
	}
}
