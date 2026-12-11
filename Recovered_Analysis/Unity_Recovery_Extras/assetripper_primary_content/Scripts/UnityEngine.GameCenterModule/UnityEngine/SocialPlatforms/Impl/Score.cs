using System;

namespace UnityEngine.SocialPlatforms.Impl;

public class Score : IScore
{
	private DateTime m_Date;

	private string m_FormattedValue;

	private string m_UserID;

	private int m_Rank;

	public string leaderboardID { get; set; }

	public long value { get; set; }

	public Score(string leaderboardID, long value)
	{
	}

	public Score(string leaderboardID, long value, string userID, DateTime date, string formattedValue, int rank)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
