using System;

namespace SYBO.Auth.AppleSignIn;

[Serializable]
public class AppleCredentials
{
	public string UserId;

	public string UserName;

	public string UserEmail;

	public string Token;

	public UserDetectionStatus DetectionStatus;
}
