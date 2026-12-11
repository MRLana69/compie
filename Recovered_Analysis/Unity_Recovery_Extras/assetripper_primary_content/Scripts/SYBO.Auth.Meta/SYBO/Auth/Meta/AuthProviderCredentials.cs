using System.Collections.Generic;

namespace SYBO.Auth.Meta;

public class AuthProviderCredentials
{
	public AuthProvider Provider;

	public Dictionary<string, object> Parameters;

	public AuthProviderCredentials(AuthProvider provider, Dictionary<string, object> parameters)
	{
	}

	public static AuthProviderCredentials ForFacebook(string accessToken)
	{
		return null;
	}

	public static AuthProviderCredentials ForGamecenter(string playerId, string signature, string publicKeyUrl, string salt, ulong timestamp)
	{
		return null;
	}

	public static AuthProviderCredentials ForPlay(string authCode)
	{
		return null;
	}

	public static AuthProviderCredentials ForApple(string token)
	{
		return null;
	}

	public static AuthProviderCredentials ForAmazon(string token)
	{
		return null;
	}
}
