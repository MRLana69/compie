using System;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class UserStatsModel : ModelBase
	{
		public const string FilePath = "user_stats.json";

		[CompilerGenerated]
		private Action<long> m_OnHighScoreChanged;

		[DataMember]
		public int TotalRuns;

		[DataMember]
		public int TotalIAPs;

		[DataMember]
		public int TotalIAPCurrencySpent;

		[DataMember]
		public DateTime LastIAPDate;

		[DataMember]
		public int LastIAPTier;

		[DataMember]
		public float TotalTimeInRuns;

		[DataMember]
		public long Highscore;

		[DataMember]
		public DateTime LastStoredDailyLogin;

		[DataMember]
		public int NumSessions;

		[DataMember]
		public int DaysPlayed;

		[DataMember]
		public DateTime LastDatePlayed;

		[DataMember]
		public DateTime PrevDateLastPlayed;

		public override string Identifier => null;

		public override string FileName => null;

		public int CurrentRun => 0;

		public event Action<long> OnHighScoreChanged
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

		public void ProcessIAP(int referenceCost, int referenceTier, DateTime time)
		{
		}

		public void AddTotalRuns(int value)
		{
		}

		public void SetHighscore(long value)
		{
		}

		public void CountNewSession(DateTime time)
		{
		}

		public void TryToCountNewDay(DateTime time)
		{
		}

		private bool CheckAndCountNewDayPlayed(DateTime time)
		{
			return false;
		}
	}
}
