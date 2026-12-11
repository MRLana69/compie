using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Auth.GameCenter;

internal class GameCenterPlugin
{
	public delegate void GameCenterRequestCredentialsDelegate(int result, GameCenterRequestCredentialsWrapper info);

	private static TaskCompletionSource<GameCenterAuthRequest> _gameCenterTcs;

	private static Log _logger;

	public GameCenterPlugin(Log logger)
	{
	}

	public Task<GameCenterAuthRequest> StartAuthRequest(CancellationToken ct)
	{
		return null;
	}

	private static void OnRequestCredentialsComplete(int result, GameCenterRequestCredentialsWrapper info)
	{
	}
}
