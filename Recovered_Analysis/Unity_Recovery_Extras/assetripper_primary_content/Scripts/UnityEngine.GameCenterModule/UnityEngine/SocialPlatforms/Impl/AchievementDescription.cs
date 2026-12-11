namespace UnityEngine.SocialPlatforms.Impl;

public class AchievementDescription
{
	private string m_Title;

	private Texture2D m_Image;

	private string m_AchievedDescription;

	private string m_UnachievedDescription;

	private bool m_Hidden;

	private int m_Points;

	public string id { get; set; }

	public string title => null;

	public string achievedDescription => null;

	public string unachievedDescription => null;

	public bool hidden => false;

	public int points => 0;

	public AchievementDescription(string id, string title, Texture2D image, string achievedDescription, string unachievedDescription, bool hidden, int points)
	{
	}

	public override string ToString()
	{
		return null;
	}
}
