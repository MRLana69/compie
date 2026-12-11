using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Auth.GameCenter;

public class GameCenterAuthentication
{
	private readonly Log _logger;

	private GameCenterCredentials _credentials;

	private GameCenterPlugin _authPlugin;

	public bool IsAvailable => false;

	public GameCenterAuthentication(Log logger)
	{
	}

	public Task<GameCenterCredentials> RequestCredentials(CancellationToken ct)
	{
		return null;
	}

	private Task<bool> ConnectGameCenterAsync()
	{
		return null;
	}

	private Task<GameCenterCredentials> StartLoginFlow(CancellationToken ct)
	{
		return null;
	}
}
