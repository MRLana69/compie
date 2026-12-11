using SYBO.Ads.Services;

namespace SYBO.Ads.NativeBridge;

public class NativeBridgeService<TBridge, TRequest, TResponse> : BaseService<TRequest, TResponse> where TBridge : NativeBridgeHelper<TBridge> where TRequest : NativeServiceRequest<TResponse> where TResponse : NativeServiceResponse, new()
{
	private const string ParseExceptionError = "Could not parse result";

	private readonly TBridge _bridge;

	private TResponse _lastResponse;

	private void OnReceivedResponseFromBridge(string json)
	{
	}

	protected override TResponse GenerateNewResponse(ResponseStatus status, int id)
	{
		return null;
	}

	protected override void OnStartRequest(TRequest request)
	{
	}

	protected override bool IsRequestCompleted(TRequest request)
	{
		return false;
	}
}
