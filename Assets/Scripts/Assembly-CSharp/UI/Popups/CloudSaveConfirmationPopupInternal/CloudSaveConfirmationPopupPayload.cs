using System;

namespace UI.Popups.CloudSaveConfirmationPopupInternal
{
	public class CloudSaveConfirmationPopupPayload
	{
		public enum ConfirmationState
		{
			Disconnect = 0,
			KeepLocal = 1,
			KeepOnline = 2,
			LoadProgress = 3
		}

		public static readonly CloudSaveConfirmationPopupPayload DISCONNECT_PAYLOAD;

		public static readonly CloudSaveConfirmationPopupPayload KEEP_LOCAL_PAYLOAD;

		public static readonly CloudSaveConfirmationPopupPayload KEEP_ONLINE_PAYLOAD;

		public static readonly CloudSaveConfirmationPopupPayload LOAD_PROGRESS_PAYLOAD;

		public Action goodButtonClicked;

		public Action badButtonClicked;

		public string text;

		public string badButtonText;

		public string goodButtonText;

		public string cornerIcon;

		public string cornerAccentIcon;

		public string flurryParameter;

		public static CloudSaveConfirmationPopupPayload activePayload { get; private set; }

		public static void PreparePayload(ConfirmationState state, Action goodButtonClicked, Action badButtonClicked)
		{
		}
	}
}
