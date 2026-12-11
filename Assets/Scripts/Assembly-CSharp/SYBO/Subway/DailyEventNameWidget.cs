using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyEventNameWidget : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProLocalized _firstLabel;

		[SerializeField]
		private TextMeshProLocalized _secondLabel;

		private string _eventId;

		public void SetEventText(string eventId)
		{
		}

		private string GetLocalizedTextFirst()
		{
			return null;
		}

		private string GetLocalizedTextSecond()
		{
			return null;
		}

		private string GetSplitName(bool first)
		{
			return null;
		}
	}
}
