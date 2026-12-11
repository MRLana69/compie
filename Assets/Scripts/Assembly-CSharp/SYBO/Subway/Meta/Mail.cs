using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	[Serializable]
	[DataContract]
	public class Mail : IComparable
	{
		private const string HtmtLinksRegexPattern = "<link=([^>]*)>([^<]*)";

		private const string HtmtImgRegexPattern = "<img ([^>]*)>([^<]*)";

		private static readonly Regex HtmlLinksRegex;

		private static readonly Regex HtmlImgRegex;

		[DataMember]
		public string ID;

		[DataMember]
		public DateTime Sent;

		[DataMember]
		public DateTime Expires;

		[DataMember]
		public MailActor Sender;

		[DataMember]
		public MailActor Receiver;

		[DataMember]
		public string Header;

		[DataMember]
		public string Body;

		[DataMember]
		public string Link;

		[DataMember]
		public string LinkLabel;

		[DataMember]
		public List<RewardItemData> Attachments;

		[DataMember]
		public ImageReference HeaderImageReference;

		[DataMember]
		public ImageReference BodyImageReference;

		[DataMember]
		public MailSourceType MailSourceType;

		[DataMember]
		public string InboxIcon;

		[DataMember]
		public MailReadStrategy ReadStrategy;

		[CompilerGenerated]
		private Action m_OnChanged;

		public bool IsRead;

		public bool HasAttachments => false;

		public bool HasLink => false;

		public bool HasImageReferences => false;

		public event Action OnChanged
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public bool HasExpiration()
		{
			return false;
		}

		public void MarkAsRead()
		{
		}

		public void Process()
		{
		}

		public int CompareTo(object obj)
		{
			return 0;
		}

		public Mail Clone()
		{
			return null;
		}
	}
}
