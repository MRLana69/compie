using System;

namespace SYBO.Subway.Meta
{
	public class LocalNotification
	{
		private string _originalBodyText;

		public string BodyText => null;

		public DateTime LocalDeliveryTime { get; set; }

		public int Priority { get; }

		public LocalNotification(string bodyText, DateTime localDeliveryTime, int priority)
		{
		}
	}
}
