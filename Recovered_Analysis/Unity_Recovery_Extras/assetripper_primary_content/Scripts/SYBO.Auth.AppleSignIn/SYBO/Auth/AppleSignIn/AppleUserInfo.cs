namespace SYBO.Auth.AppleSignIn;

public struct AppleUserInfo
{
	public string userId;

	public string email;

	public string displayName;

	public string idToken;

	public string error;

	public bool userHasCancelled;

	public UserDetectionStatus userDetectionStatus;
}
