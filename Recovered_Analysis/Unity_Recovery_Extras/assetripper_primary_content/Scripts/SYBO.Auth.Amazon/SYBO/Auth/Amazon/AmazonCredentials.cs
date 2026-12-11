using System;

namespace SYBO.Auth.Amazon;

[Serializable]
public class AmazonCredentials
{
	public string UserID;

	public string UserName;

	public string AuthToken;
}
