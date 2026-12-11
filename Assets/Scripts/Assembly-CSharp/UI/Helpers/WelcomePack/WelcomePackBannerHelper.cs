using System.Collections.Generic;
using InApp;
using InAppPurchase;
using Kiloo.Common.Backend.PurchaseValidation;
using UI.Generic;
using UI.Generic.Layout;
using UI.RenderTexture;
using UI.Screens.StoreScreenInternal;
using UnityEngine;

namespace UI.Helpers.WelcomePack
{
	public class WelcomePackBannerHelper : MonoBehaviour
	{
		[SerializeField]
		private UILabel _title;

		[SerializeField]
		private UILabel _boardName;

		[SerializeField]
		private DefaultRenderTextureSetup _mainCellRenderTextureSetup;

		[SerializeField]
		private UILabel _cell1Label;

		[SerializeField]
		private UILabel _cell2Label;

		[SerializeField]
		private UILabel _cell3Label;

		[SerializeField]
		private UIButtonOverlayOff _buyButton;

		[SerializeField]
		private Layout _buyButtonLayout;

		[SerializeField]
		private UILabel _buyButtonLabel;

		[SerializeField]
		private UISprite _buyButtonCheckedSprite;

		[SerializeField]
		private UILabel _timerTextLabel;

		[SerializeField]
		private AlignTimer _alignTimer;

		private bool _initiated;

		private string _lastScreenNameWhenPressingBuy;

		private TimerHelper _timer;

		private InAppItemModel _inAppPack;

		private void OnEnable()
		{
		}

		public void Init()
		{
		}

		private void Update()
		{
		}

		private void LoadInAppPackIfNotLoaded()
		{
		}

		private void Setup()
		{
		}

		private void UpdateButton()
		{
		}

		private void SetupModels()
		{
		}

		private void SetupLabels(List<InAppItemModel.BundleItem> content)
		{
		}

		private void GoToBuyState()
		{
		}

		private void GoToPurchasedState()
		{
		}

		private void OnDisable()
		{
		}

		public void OnPurchaseClick()
		{
		}

		private void OnItemRestoreFinished(RestoreFinishedResult result)
		{
		}

		private void OnPurchaseClickInPopup(UIScreenController uiScreenController)
		{
		}

		private void OnPurchaseSuccess(string productId, bool wasRestored, IPurchaseValidationResult validationResult)
		{
		}
	}
}
