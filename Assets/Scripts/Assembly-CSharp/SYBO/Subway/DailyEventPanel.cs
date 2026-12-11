using SYBO.Components.Localization.UIIntegration;
using UnityEngine;

namespace SYBO.Subway
{
	public class DailyEventPanel : MonoBehaviour
	{
		[SerializeField]
		private UITimeIndicator _timeIndicator;

		[SerializeField]
		private DailyEventNameWidget _eventName;

		[SerializeField]
		[Space]
		private TextMeshProLocalized _descriptionBoxTopText;

		[SerializeField]
		private TextMeshProLocalized _descriptionBoxBottomText;

		protected string EventId { get; private set; }

		public UITimeIndicator TimeIndicator => null;

		public virtual void SetData(string eventId)
		{
		}

		public virtual void SetRenderElements(Camera renderCamera, Transform modelsRoot)
		{
		}

		public virtual void Cleanup()
		{
		}

		protected virtual void SetEventName()
		{
		}

		protected virtual void SetDescriptionBoxTexts()
		{
		}

		protected virtual string GetHeadlineText()
		{
			return null;
		}

		protected virtual string GetDescriptionText()
		{
			return null;
		}
	}
}
