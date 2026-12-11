using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway
{
	public class SeasonHuntInfoPopup : Slice
	{
		private const string HuntHeaderKey = "ui.seasonHuntInfoPopup.seasonHunt_header";

		private const string HuntDescriptionKey = "ui.seasonHuntInfoPopup.seasonHunt_description";

		private const string EventCoinsHeaderKey = "ui.seasonHuntInfoPopup.eventCoins_header";

		private const string EventCoinsDescriptionKey = "ui.seasonHuntInfoPopup.eventCoins_description";

		[SerializeField]
		private TextMeshProLocalized _headerText;

		[SerializeField]
		private ImageLoader _cityLoader;

		[SerializeField]
		private SeasonHuntTokenImageLoader _tokenLoader;

		[SerializeField]
		private SeasonInfoWidget[] _tipWidgets;

		[SerializeField]
		private UITimeUpdater _timer;

		[SerializeField]
		private GameObject _timerRoot;

		[SerializeField]
		private GameObject _seasonEndRoot;

		public override void PrepareShow()
		{
		}
	}
}
