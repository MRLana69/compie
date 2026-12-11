using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class WelcomeCityPopupSlice : Slice
	{
		private const string WelcomeToKey = "ui.seasonAndCityPopup.welcomeToCity";

		private const string TooltipTokenKey = "ui.seasonAndCityPopup.tooltipSeasonTokens";

		private const string TooltipEventCoinsKey = "ui.seasonAndCityPopup.tooltipEventcoins";

		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private ImageLoader _tokenLoader;

		[SerializeField]
		private ImageLoader _cityIconLoader;

		[SerializeField]
		private UITimeUpdater _timer;

		[SerializeField]
		private SYBOButton _tokenButton;

		[SerializeField]
		private SYBOButton _eventCoinsButton;

		[SerializeField]
		private GameObject _timerRoot;

		[SerializeField]
		private GameObject _seasonEndRoot;

		private string _cityIdRaw;

		protected override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public override void PrepareShow()
		{
		}

		private void ShowTokenTooltip()
		{
		}

		private void ShowEventcoinsTooltip()
		{
		}

		private string GetWelcomeToTextLocalized()
		{
			return null;
		}
	}
}
