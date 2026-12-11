using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data.Challenge;
using SYBO.Subway.Meta.Models.Challenge;
using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class ChallengeTravelWidget : MonoBehaviour
	{
		private const string UnlockForFormatKey = "ui.challenge.unlockFor";

		private const string TravelErrorHeadlineKey = "ui.common.downloadFailed";

		private const string TravelErrorMessageKey = "ui.errors.description_02";

		private const string PlayButtonKey = "ui.flow.play";

		private const string EnterButtonKey = "ui.buttonTexts.enter";

		private const string StartButtonKey = "ui.common.start";

		private const string StageButtonKey = "ui.buttonTexts.startStage";

		private const string TooltipClaimStage = "ui.challengeCity.tooltip_claim_stage";

		private const string TooltipGatedStage = "ui.challengeCity.tooltip_gated_stage";

		[SerializeField]
		private SYBOButton _purchaseButton;

		[SerializeField]
		private TextMeshProLocalized _travelPurchaseText;

		[SerializeField]
		private PriceDisplay _travelPriceDisplay;

		[SerializeField]
		private SYBOButton _travelButton;

		[SerializeField]
		private TextMeshProLocalized _travelDurationText;

		[SerializeField]
		private SYBOButton _freeTravelButton;

		[SerializeField]
		private TextMeshProLocalized _travelButtonText;

		[SerializeField]
		private SYBOButton _disabledButton;

		[SerializeField]
		private TextMeshProLocalized _disabledButtonText;

		[SerializeField]
		private bool _showWhenGated;

		[SerializeField]
		private string _customTextButtonKey;

		[SerializeField]
		[Space]
		private Image _parentBgImage;

		[SerializeField]
		private GameObject _parentGradient;

		private AccessState _state;

		private ParticipationCost _participationCost;

		private ChallengeInstanceData _challengeInstance;

		private ChallengeManager _challengeManager;

		private bool _forceTravel;

		private string _sourceView;

		[SerializeField]
		private RectTransform _anchorPoint;

		[SerializeField]
		private RectTransform _tooltipContainer;

		public void Initialize(ChallengeInstanceData challengeInstance, bool forceTravel = false, string sourceView = null)
		{
		}

		public void UpdateVisuals(AccessState state)
		{
		}

		private void SetButtonText()
		{
		}

		private void HandleTooltip()
		{
		}

		private void HandleTryPurchaseAccess()
		{
		}

		private void HandleTryToTravel()
		{
		}

		private void HandleSelectedCrew()
		{
		}

		private void HandleTravel()
		{
		}

		private void NavigateToMainMenu()
		{
		}

		private void HandleSelectCrew()
		{
		}

		private void HandleLoadCitySuccess()
		{
		}

		private void HandleLoadCityFailure()
		{
		}

		public void OnDestroy()
		{
		}

		public void Dismiss()
		{
		}
	}
}
