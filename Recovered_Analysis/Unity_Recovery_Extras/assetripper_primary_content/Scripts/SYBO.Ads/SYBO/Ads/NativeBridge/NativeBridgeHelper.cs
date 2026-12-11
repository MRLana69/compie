using System;
using SYBO.Singletons;
using UnityEngine;

namespace SYBO.Ads.NativeBridge;

public abstract class NativeBridgeHelper<TBridge> : SingletonMonoBehaviour<NativeBridgeHelper<TBridge>> where TBridge : MonoBehaviour
{
	public Action<string> OnReceivedResponse;

	public override void Initialize()
	{
	}

	public override void InitializeForEditor()
	{
	}

	public virtual void ExecuteRequest<TRequest, TResponse>(TRequest request) where TRequest : NativeServiceRequest<TResponse> where TResponse : NativeServiceResponse
	{
	}

	public void OnActionComplete(string json)
	{
	}
}
