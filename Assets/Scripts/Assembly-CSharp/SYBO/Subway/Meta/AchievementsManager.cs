using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Subway.Meta.Data;

namespace SYBO.Subway.Meta
{
	public class AchievementsManager
	{
		[CompilerGenerated]
		private Action m_AchievementsUpdated;

		[CompilerGenerated]
		private Action m_AchievementsStateSaved;

		private readonly List<Achievement> _achievements;

		public List<Achievement> AllAchievements => null;

		public event Action AchievementsUpdated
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

		public event Action AchievementsStateSaved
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

		private void OnProfileLoaded(ProfileModel model)
		{
		}

		private void OnDataProcessed()
		{
		}

		private void PrepareAchievements()
		{
		}

		public void CollectAchievement(Achievement achievement)
		{
		}

		public void SaveState()
		{
		}

		public Achievement GetAchievement(string type)
		{
			return null;
		}

		public List<TrophyData> GetTrophySets()
		{
			return null;
		}

		public List<string> GetAllTrophyTargets()
		{
			return null;
		}

		public TrophyData GetTrophySet(string setId)
		{
			return null;
		}

		public int GetTrophyAchievementProgress(string setId)
		{
			return 0;
		}

		public void RefreshProgressRatios()
		{
		}

		public float GetProgressRatio(Achievement achievement)
		{
			return 0f;
		}
	}
}
