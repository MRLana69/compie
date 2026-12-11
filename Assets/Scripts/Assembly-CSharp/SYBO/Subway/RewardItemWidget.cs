using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class RewardItemWidget : BaseRewardWidget
	{
		private const string DefaultCurrencyFormat = "+{0}";

		[SerializeField]
		protected GameObject _nonCityRewardDisplayRoot;

		[SerializeField]
		protected TextMeshProLocalized _nameText;

		[SerializeField]
		protected Image _iconImage;

		[SerializeField]
		protected CurrencyImage _currencyImage;

		[SerializeField]
		protected Image _inlineTextIcon;

		[SerializeField]
		protected GameObject _cityRewardDisplayRoot;

		[SerializeField]
		protected TextMeshProLocalized _cityNameText;

		[SerializeField]
		protected Image _cityIconImage;

		[SerializeField]
		protected Transform _3DModelRoot;

		[SerializeField]
		private OutfitVisualMode _characterVisualMode;

		[SerializeField]
		protected CharacterRenderImage _characterRenderImage;

		[SerializeField]
		protected HoverboardRenderImage _hoverboardRenderImage;

		[SerializeField]
		protected AddedMultiplierWidget _multiplierWidget;

		[SerializeField]
		private ImageLoader _iconImageLoader;

		[SerializeField]
		private SeasonHuntTokenImageLoader _tokenLoader;

		[SerializeField]
		private bool _ignoreCustomCurrencyFormat;

		[SerializeField]
		private bool _showCurrencyType;

		private string _currencyFormat;

		private int _currencyValue;

		private CurrencyType _currencyType;

		private CharacterOutfitIdentifier _characterIdentifier;

		private BoardUpgradeIdentifier _boardIdentifier;

		private string _cityId;

		[NonSerialized]
		private LootBoxData _lootBoxData;

		private UIItemVisualsSystem _itemVisualsSystem;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot)
		{
		}

		public override void SetData(RewardItemData rewardItemData)
		{
		}

		public void SetData(RewardItemData rewardItemData, bool show3DModel = false, bool showText = true)
		{
		}

		private void ShowScoreMultiplier(RewardItemData rewardItemData)
		{
		}

		private void ShowUpgrade(RewardItemData rewardItemData)
		{
		}

		private string GetDoubleCoinsText()
		{
			return null;
		}

		private string GetTokenMultiplierText()
		{
			return null;
		}

		public override void Cleanup()
		{
		}

		private void CleanupPrevious()
		{
		}

		private void ShowLootBox(string id, bool show3DModel, bool showText = true)
		{
		}

		private string GetLootBoxNameInternal()
		{
			return null;
		}

		private void ShowCurrency(CurrencyType currencyType, int value, bool show3DModel)
		{
		}

		private void ShowSeasonHuntToken(int value, bool show3DModel)
		{
		}

		private void ShowCity(string cityId)
		{
		}

		private string GetCityNameInternal()
		{
			return null;
		}

		private void ShowCharacter(CharacterOutfitIdentifier characterIdentifier)
		{
		}

		private string ShowCharacterNameInternal()
		{
			return null;
		}

		private void ShowHoverboard(BoardUpgradeIdentifier boardIdentifier)
		{
		}

		private string ShowBoardNameInternal()
		{
			return null;
		}

		protected virtual void SetMultiplierText(int value)
		{
		}

		protected virtual void SetCurrencyText(BaseCurrencyVisuals currencyVisuals, int value)
		{
		}

		protected virtual void SetSeasonTokenText(int value)
		{
		}

		private string OnSetCurrencyTextInternal()
		{
			return null;
		}

		public void OnDisable()
		{
		}
	}
}
