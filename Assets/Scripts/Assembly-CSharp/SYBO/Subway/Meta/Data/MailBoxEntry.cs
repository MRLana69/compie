using System;
using SYBO.Components.JsonValidator;

namespace SYBO.Subway.Meta.Data
{
	[Serializable]
	public class MailBoxEntry
	{
		[Required]
		public string ID;

		public RequirementsCollection ReceiverRequirements;

		[Required]
		public DateTime StartTime;

		public DateTime EndTime;

		public string Body;

		public string Header;

		public string Link;

		public string LinkLabel;

		public string InboxIcon;

		public string BodyImageUrl;

		public string BodyImageKey;

		public int BodyImageWidth;

		public int BodyImageHeight;

		public RewardItemData[] Attachments;

		public MailReadStrategy ReadStrategy;
	}
}
