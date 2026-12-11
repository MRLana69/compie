using System;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;
using SYBO.Subway.Meta.Analytics;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class WordHuntManager
	{
		public WordHuntInstanceData WordHuntInstance;

		[CompilerGenerated]
		private Action m_OnWordHuntProgress;

		[CompilerGenerated]
		private Action m_OnWordHuntCompleted;

		private WordHuntCompletedDataEvent _analyticsEvent;

		private Log _logger;

		public event Action OnWordHuntProgress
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

		public event Action OnWordHuntCompleted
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

		private void OnProfileLoaded(ProfileModel profile)
		{
		}

		private void OnGameDataProcessed()
		{
		}

		public void Refresh()
		{
		}

		private string GetCurrentWord()
		{
			return null;
		}

		public void WordHuntLetterPickedUp()
		{
		}

		public int GetCurrentWordIndex()
		{
			return 0;
		}

		public RewardItemData[] GetWordHuntRewards()
		{
			return null;
		}

		private void NotifyWordHuntCompleted()
		{
		}

		private void NotifyLetterUpdated()
		{
		}
	}
}
