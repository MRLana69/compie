using System;
using SYBO.Ads.Services;

namespace SYBO.Ads.NativeBridge;

[Serializable]
public class NativeServiceResponse : BaseServiceResponse
{
	public string error;
}
