using System.Threading;
using System.Threading.Tasks;
using SYBO.Core.Logging;

namespace SYBO.Auth.Amazon;

public class AmazonAuthentication
{
	private readonly Log _logger;

	private AmazonCredentials _credentials;

	private AmazonAuthPlugin _authPlugin;

	public bool IsAvailable => false;

	public AmazonAuthentication(Log logger)
	{
	}

	public Task<AmazonCredentials> RequestCredentials(CancellationToken ct)
	{
		return null;
	}

	public void Disconnect()
	{
	}

	private Task<AmazonCredentials> StartLoginFlow(CancellationToken ct)
	{
		return null;
	}
}
