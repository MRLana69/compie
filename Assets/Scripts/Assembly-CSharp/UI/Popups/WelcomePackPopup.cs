using System.Collections.Generic;
using InApp;
using InAppPurchase;
using Kiloo.Common.Backend.PurchaseValidation;
using UI.Generic;
using UI.RenderTexture;
using UnityEngine;

namespace UI.Popups
{
	public class WelcomePackPopup : UIPopup
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _subtitle;

		[SerializeField]
		private GameObject _hoverBoardRenderObject;

		[SerializeField]
		private UILabel _boardName;

		[SerializeField]
		private DefaultRenderTextureSetup _mainCellRenderTextureSetup;

		[SerializeField]
		private UISprite _bgSprite;

		[SerializeField]
		private UILabel _cell1Label;

		[SerializeField]
		private UISprite _cell1Bg;

		[SerializeField]
		private UILabel _cell2Label;

		[SerializeField]
		private UISprite _cell2Bg;

		[SerializeField]
		private UILabel _cell3Label;

		[SerializeField]
		private UISprite _cell3Bg;

		[SerializeField]
		private UILabel _buyButtonLabel;

		[SerializeField]
		private TimerHelper _timerPrefab;

		[SerializeField]
		private UIWidget _timerContainer;

		private TimerHelper _timer;

		private InAppItemModel _inAppPack;

		private string _lastScreenNameWhenPressingBuy;

		protected override float screenOffset => 0f;

		private void LoadInAppPackIfNotLoaded()
		{
		}

		protected override void Init()
		{
		}

		private void SetColors()
		{
		}

		protected override void Show()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public override void GainFocus()
		{
		}

		public override void LoseFocus()
		{
		}

		private void SetupLabels(List<InAppItemModel.BundleItem> content)
		{
		}

		private void SetupTimer()
		{
		}

		private void SetupModels()
		{
		}

		public void OnPurchaseClick()
		{
		}

		private void OnPurchaseClickInPopup(UIScreenController uiScreenController)
		{
		}

		private void OnItemRestoreFinished(RestoreFinishedResult result)
		{
		}

		public void OnCloseButtonClicked()
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}
	}
}
