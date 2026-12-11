namespace SYBO.Subway.Analytics
{
	public class SaveGameTransferEvent : AnalyticsDataEvent
	{
		public enum TransferStatus
		{
			None = 0,
			Requested = 1,
			Failed = 2,
			Successful = 3
		}

		private const string TransferLocalDescription = "Local";

		private const string TransferCloudDescription = "Cloud";

		private const string Status = "status";

		private const string Transfer = "transfer";

		public SaveGameTransferEvent()
			: base(null)
		{
		}

		public AnalyticsDataEvent Configure(bool isCloudTransfer, TransferStatus status)
		{
			return null;
		}
	}
}
