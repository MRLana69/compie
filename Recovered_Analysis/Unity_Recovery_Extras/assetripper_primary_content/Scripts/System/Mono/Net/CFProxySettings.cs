using System;

namespace Mono.Net;

internal class CFProxySettings
{
	private static IntPtr kCFNetworkProxiesHTTPEnable;

	private static IntPtr kCFNetworkProxiesHTTPPort;

	private static IntPtr kCFNetworkProxiesHTTPProxy;

	private static IntPtr kCFNetworkProxiesProxyAutoConfigEnable;

	private static IntPtr kCFNetworkProxiesProxyAutoConfigJavaScript;

	private static IntPtr kCFNetworkProxiesProxyAutoConfigURLString;

	private CFDictionary settings;

	public CFDictionary Dictionary => null;

	static CFProxySettings()
	{
	}

	public CFProxySettings(CFDictionary settings)
	{
	}
}
