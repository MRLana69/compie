using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class MailBoxManager
	{
		[CompilerGenerated]
		private Action m_OnMailUpdated;

		public List<Mail> Mailbox;

		private readonly TimeSpan _fetchCooldown;

		private DateTime _lastFetch;

		private Log _logger;

		private MailReadEvent _mailReadAnalyticsEvent;

		private bool _checkInProgress;

		private bool NeedsRefresh { get; set; }

		public event Action OnMailUpdated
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

		public void Initialize()
		{
		}

		private void OnGameDataProcessed()
		{
		}

		private void OnProfileMerged(ProfileModel profile)
		{
		}

		public int GetUnreadCount()
		{
			return 0;
		}

		public void FetchMail()
		{
		}

		public Task FetchMail(CancellationToken ct)
		{
			return null;
		}

		private int SortByDate(Mail x, Mail y)
		{
			return 0;
		}

		public Mail GetFirstUnreadWithIcon()
		{
			return null;
		}

		private Mail ToMail(MailBoxEntry entry, bool isRead)
		{
			return null;
		}

		public Task MarkRead(Mail mail)
		{
			return null;
		}

		public Task<List<RewardItemData>> ClaimMail(Mail mail)
		{
			return null;
		}

		public void AddMailManually(Mail newMail)
		{
		}
	}
}
