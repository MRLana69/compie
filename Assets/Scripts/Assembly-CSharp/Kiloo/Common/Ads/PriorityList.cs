using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Kiloo.Common.Ads
{
	public class PriorityList
	{
		private int _numberOfFails;

		private int _currentPriority;

		private DateTime _timeOfProviderChange;

		private readonly List<string> _exhaustedProviders;

		private IList<AdProviderInfo> _priorityList;

		private IAdSettingsProvider _settings;

		private AdType _adType;

		private string _waterfallID;

		[CompilerGenerated]
		private Action m_changedProvider;

		[CompilerGenerated]
		private Action m_resetToTop;

		public AdProviderInfo currentProvider { get; private set; }

		public string currentProviderID => null;

		public string currentProviderTier => null;

		public bool wrapped { get; set; }

		public bool hasProviders => false;

		private int maxPriorityInList => 0;

		public bool reachedLastProvider => false;

		public event Action changedProvider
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

		public event Action resetToTop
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

		public PriorityList(string waterfallID, AdType adType, IAdSettingsProvider settings, AdCacheSlotInfo adCacheSlotInfo)
		{
		}

		public bool IncrementNumberOfFails()
		{
			return false;
		}

		public void CheckIfProviderExpired()
		{
		}

		private void MarkCurrentProviderAsExhausted()
		{
		}

		private void ClearExhaustedProviders()
		{
		}

		public void ChangeToNextProvider()
		{
		}

		public void ResetToTop()
		{
		}

		public List<AdProviderInfo> GetProviderList()
		{
			return null;
		}

		private void ChooseProvider(IList<AdProviderInfo> possibleProviders)
		{
		}
	}
}
