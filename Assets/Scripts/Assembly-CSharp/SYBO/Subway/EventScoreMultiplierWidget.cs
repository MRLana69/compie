using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway
{
	public class EventScoreMultiplierWidget : ScoreMultiplierInfoWidget
	{
		[SerializeField]
		private TextMeshProLocalized _eventNameLabel;

		[SerializeField]
		private UITimeIndicator _timeIndicator;

		public override void SetData(AddedScoreMultiplier multiplierObject)
		{
		}
	}
}
