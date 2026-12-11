using UnityEngine;

namespace SYBO.Components.Analytics
{
	public class TransferEvent<T> where T : AnalyticsEvent
	{
		[SerializeField]
		private string name;

		[SerializeField]
		private T eventData;

		public TransferEvent(T eventData, string name)
		{
		}

		public T GetEventData()
		{
			return null;
		}
	}
}
