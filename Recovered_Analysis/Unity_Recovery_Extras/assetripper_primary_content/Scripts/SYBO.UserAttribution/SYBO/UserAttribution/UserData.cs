namespace SYBO.UserAttribution;

public struct UserData
{
	public string UserID { get; } = null;

	public bool GDPRConsentGiven { get; set; } = false;

	public UserData(string userId, bool consent)
	{
	}

	public bool Validate()
	{
		return false;
	}
}
