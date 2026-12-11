using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Auth.AppleSignIn;

public class AppleSignInAuthentication
{
	private readonly Log _logger;

	private AppleCredentials _credentials;

	private AppleSignInPlugin _authPlugin;

	public bool IsAvailable => false;

	public AppleSignInAuthentication(Log logger)
	{
	}

	public Task<AppleUserCredentialState> GetCredentialsState(string userID, CancellationToken ct)
	{
		return null;
	}

	public Task<AppleCredentials> RequestCredentials(CancellationToken ct)
	{
		return null;
	}

	private Task<AppleCredentials> StartLoginFlow(CancellationToken ct)
	{
		return null;
	}
}
