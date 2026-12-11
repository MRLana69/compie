namespace UnityEngine.SocialPlatforms.Impl;

public class Leaderboard
{
	private bool m_Loading;

	private IScore m_LocalUserScore;

	private uint m_MaxRange;

	private IScore[] m_Scores;

	private string m_Title;

	private string[] m_UserIDs;

	public string id { get; set; }

	public UserScope userScope { get; set; }

	public Range range { get; set; }

	public TimeScope timeScope { get; set; }

	public override string ToString()
	{
		return null;
	}

	public void SetScores(IScore[] scores)
	{
	}

	public void SetTitle(string title)
	{
	}
}
