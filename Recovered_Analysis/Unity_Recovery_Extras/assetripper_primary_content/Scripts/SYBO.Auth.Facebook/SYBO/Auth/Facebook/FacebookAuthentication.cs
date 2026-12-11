using System.Threading;
using System.Threading.Tasks;
using Facebook.Unity;
using SYBO.Core.Logging;

namespace SYBO.Auth.Facebook;

public class FacebookAuthentication
{
	private readonly Log _logger;

	private FacebookCredentials _credentials;

	public bool IsConnected => false;

	public FacebookAuthentication(Log logger)
	{
	}

	public Task<bool> Init(bool hasUserConsent)
	{
		return null;
	}

	public Task<FacebookCredentials> RequestCredentials(CancellationToken ct, params string[] permissions)
	{
		return null;
	}

	public void Disconnect()
	{
	}

	private Task<bool> InitFacebookAsync(bool consentGiven)
	{
		return null;
	}

	private void SetConsent(bool consentGiven)
	{
	}

	private Task<ILoginResult> ConnectToFacebookAsync(params string[] permissions)
	{
		return null;
	}
}
