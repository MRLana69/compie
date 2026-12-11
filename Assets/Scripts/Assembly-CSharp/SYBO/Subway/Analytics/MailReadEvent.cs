namespace SYBO.Subway.Analytics
{
	public class MailReadEvent : AnalyticsDataEvent
	{
		private const string MailID = "mail_id";

		private const string Header = "header";

		private const string HasAttachment = "has_attachment";

		public MailReadEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(string id, string header, bool hasAttachment)
		{
			return null;
		}
	}
}
