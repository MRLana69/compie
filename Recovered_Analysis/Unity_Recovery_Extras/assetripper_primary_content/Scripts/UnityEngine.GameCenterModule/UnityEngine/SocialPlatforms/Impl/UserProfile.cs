namespace UnityEngine.SocialPlatforms.Impl;

public class UserProfile : IUserProfile
{
	protected string m_UserName;

	protected string m_ID;

	private string m_legacyID;

	protected bool m_IsFriend;

	protected UserState m_State;

	protected Texture2D m_Image;

	private string m_gameID;

	public string userName => null;

	public string id => null;

	public bool isFriend => false;

	public UserState state => UserState.Online;

	public UserProfile()
	{
	}

	public UserProfile(string name, string id, bool friend, UserState state, Texture2D image)
	{
	}

	public UserProfile(string name, string teamId, string gameId, bool friend, UserState state, Texture2D image)
	{
	}

	public override string ToString()
	{
		return null;
	}

	public void SetUserName(string name)
	{
	}

	public void SetUserID(string id)
	{
	}

	public void SetImage(Texture2D image)
	{
	}
}
