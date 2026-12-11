using SYBO.Components.Localization.UIIntegration;
using SYBO.Subway.Meta.Data;
using UnityEngine;

namespace SYBO.Subway
{
	public class ScoreBonusEventBanner : PromotionPopupBanner
	{
		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private TextMeshProLocalized _eventNameLabel;

		[SerializeField]
		private TextMeshProLocalized _eventDescriptionLabel;

		[SerializeField]
		private string _defaultNameKey;

		[SerializeField]
		private string _defaultDescriptionKey;

		private string _eventName;

		private string _eventDescription;

		public override void SetData(PromotionData promotionData)
		{
		}

		private string GetEventNameLocalized()
		{
			return null;
		}

		private string GetEventDescriptionLocalized()
		{
			return null;
		}
	}
}
