using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Ads.Authorization;

internal static class ATTrackingAuthorizationPlugin
{
	public delegate void ATTrackingAuthorizationRequestDelegate(int status);

	private static TaskCompletionSource<ATTrackingManagerAuthorizationStatus> _tcs;

	public static Task<ATTrackingManagerAuthorizationStatus> RequestAuthorization(bool force, CancellationToken ct)
	{
		return null;
	}

	private static void OnRequestComplete(int status)
	{
	}
}
