using UnityEngine;
using UnityEngine.UI;

namespace SYBO.Subway
{
	public class TopRunCountryButtonWidget : SettingsButtonWidget
	{
		[SerializeField]
		private Image _pendingImage;

		[SerializeField]
		private Image _lastSelectionImage;

		[SerializeField]
		private ImageLoader _countryIconLoader;

		public void SetCountrySprite(string country)
		{
		}

		public void SetPending(bool pending)
		{
		}

		public void SetLastSelection(bool pending)
		{
		}
	}
}
