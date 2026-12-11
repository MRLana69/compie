using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace SYBO.Subway.Meta
{
	[Serializable]
	public class TopRunModel : ModelBase
	{
		public const string FilePath = "top_run.json";

		[DataMember]
		public bool HasUnclaimedReward;

		[DataMember]
		public string CurrentCountry;

		[DataMember]
		public string NextCountry;

		[DataMember]
		public long CurrentScore;

		[DataMember]
		public UnsubmittedScore UnsubmittedScore;

		[DataMember]
		public long PreviousScore;

		[DataMember]
		public string PreviousBracket;

		[DataMember]
		public DateTime StartDate;

		[DataMember]
		public DateTime LastClaimedStartDate;

		[DataMember]
		public Dictionary<string, int> FriendRuns;

		[DataMember]
		public PlayerMetaData[] CurrentTopScoreMetadata;

		public override string Identifier => null;

		public override string FileName => null;

		public void SetScore(long score)
		{
		}

		public void SetHasUnclaimedReward(bool value)
		{
		}

		public int GetFriendRuns(string userId)
		{
			return 0;
		}

		public void SetNextCountry(string country)
		{
		}

		public void SetFriendRun(FriendMetaPlayer friendMetaPlayer)
		{
		}

		public void SwapCountry()
		{
		}

		public void Reset()
		{
		}

		public void SetStartDate(DateTime dateTime)
		{
		}

		public void SetLastClaimedTournamentStartDate(DateTime dateTime)
		{
		}

		public void SetPreviousBracket(string bracket)
		{
		}

		public void SetCurrentTopScoreMetadata(PlayerMetaData[] metadata)
		{
		}

		public void ReplaceCountry(string country)
		{
		}

		public void ApplyUnsubmittedScore()
		{
		}

		public void DiscardUnsubmittedScore()
		{
		}

		public void TrySetUnsubmittedScore(long score, DateTime date, PlayerMetaData[] metadata)
		{
		}

		private void SetUnsubmittedScore(long score, DateTime date, PlayerMetaData[] metadata)
		{
		}
	}
}
