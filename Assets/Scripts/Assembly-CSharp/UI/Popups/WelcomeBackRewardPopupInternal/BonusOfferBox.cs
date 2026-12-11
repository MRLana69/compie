using UnityEngine;

namespace UI.Popups.WelcomeBackRewardPopupInternal
{
	public class BonusOfferBox : WelcomeBackRewardPopupBox
	{
		private const int BONUS_OFFER_AD_ITEM_INDEX = 0;

		[SerializeField]
		private GameObject _bonusOfferGo;

		[SerializeField]
		private UILabel _bonusOfferTitleLabel;

		[SerializeField]
		private UILabel _bonusOfferOrLabel;

		[SerializeField]
		private Transform[] _buttonParents;

		private WelcomeBackRewardItemButton[] _spawnedButtons;

		private WelcomeBackRewardItemPayload[] _buttonPayloads;

		private void Awake()
		{
		}

		private void CreateButtonPayloads()
		{
		}

		private void SpawnButtons()
		{
		}

		public void Show()
		{
		}

		private void UpdateLabels()
		{
		}

		private void UpdateButtonsWithNewItem()
		{
		}

		public void Hide()
		{
		}

		public string GetBonusOfferAdItemDescription()
		{
			return null;
		}
	}
}
