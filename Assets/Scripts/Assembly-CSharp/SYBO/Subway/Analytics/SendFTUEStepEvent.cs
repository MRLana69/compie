using UnityEngine;

namespace SYBO.Subway.Analytics
{
	public class SendFTUEStepEvent : MonoBehaviour
	{
		private FTUEStepEvent _ftueStepAnalyticsEvent;

		[SerializeField]
		private FTUEStep _step;

		public void SendAnalyticsEvent()
		{
		}
	}
}
