using System;
using SYBO.Components.Localization.UIIntegration;
using SYBO.Components.UI;
using SYBO.Subway.Meta;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class EventCoinsTopBarWidget : ShopWidget
	{
		private const string CityKey = "ui.hunts.citySeason";

		private const string EventCoinsKey = "ui.eventCoins.name";

		private const string ExpireInKey = "ui.eventCoins.expireIn";

		[SerializeField]
		private EventCoinsMiniBar _ecMiniBar;

		[SerializeField]
		private SYBOButton _infoButton;

		[Space]
		[SerializeField]
		private TextMeshProLocalized _sectionTitle;

		[SerializeField]
		private TextMeshProLocalized _expireInText;

		[SerializeField]
		private ViewportCatcher _viewportCatcher;

		private DateTime _expirationTime;

		private SeasonHunt _data;

		private string _cityID;

		private LocalizationManager _localizationManager;

		private bool _inViewport;

		public override void SetRenderElements(Camera renderCamera, Transform modelRoot, Camera orthoCamera = null, Action<bool> _onViewportCatcherChange = null)
		{
		}

		public override void BuildElement(ShopWidgetData data, int index = -1, Action<ShopWidget> onUpdateLayout = null)
		{
		}

		protected override void RefreshWidget()
		{
		}

		public override bool ShouldShowWidget(ShopWidgetData data)
		{
			return false;
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void ShowInfoPopup()
		{
		}
	}
}
