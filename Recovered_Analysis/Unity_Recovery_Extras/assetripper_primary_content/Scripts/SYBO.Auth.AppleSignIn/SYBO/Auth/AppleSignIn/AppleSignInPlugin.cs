using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Auth.AppleSignIn;

internal class AppleSignInPlugin
{
	private delegate void LoginCompleted(int result, AppleUserInfo info);

	private delegate void GetCredentialStateCompleted(AppleUserCredentialState state);

	private static TaskCompletionSource<AppleAuthRequest> _appleAuthTcs;

	private static TaskCompletionSource<AppleUserCredentialState> _appleCredentialStateTcs;

	public Task<AppleAuthRequest> StartAuthRequest(CancellationToken ct)
	{
		return null;
	}

	public Task<AppleUserCredentialState> GetCredentialState(string userID, CancellationToken ct)
	{
		return null;
	}

	private static void LoginCompletedCallback(int result, AppleUserInfo info)
	{
	}

	private static void GetCredentialStateCallback(AppleUserCredentialState state)
	{
	}
}
