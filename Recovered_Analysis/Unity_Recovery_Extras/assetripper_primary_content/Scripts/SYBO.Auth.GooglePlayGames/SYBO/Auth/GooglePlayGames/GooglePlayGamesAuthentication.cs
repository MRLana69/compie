using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Auth.GooglePlayGames;

public class GooglePlayGamesAuthentication
{
	private static TaskCompletionSource<GooglePLayGamesLoginResult> _playGamesLoginTcs;

	private static TaskCompletionSource<GooglePlayGamesCredentials> _playGamesTcs;

	private readonly Log _logger;

	private GooglePlayGamesCredentials _credentials;

	public string UserId => null;

	public bool IsAvailable => false;

	public bool IsConnected => false;

	public GooglePlayGamesAuthentication(Log logger)
	{
	}

	public Task<bool> Login()
	{
		return null;
	}

	public Task<GooglePlayGamesCredentials> RequestCredentials(CancellationToken ct)
	{
		return null;
	}

	public void Disconnect()
	{
	}

	private Task<GooglePLayGamesLoginResult> AuthenticateUserAsync()
	{
		return null;
	}

	private Task<GooglePlayGamesCredentials> StartRequestAnotherToken()
	{
		return null;
	}
}
