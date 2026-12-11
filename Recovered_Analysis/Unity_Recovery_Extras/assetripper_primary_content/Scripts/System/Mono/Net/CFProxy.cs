using System;

namespace Mono.Net;

internal class CFProxy
{
	private static IntPtr kCFProxyAutoConfigurationJavaScriptKey;

	private static IntPtr kCFProxyAutoConfigurationURLKey;

	private static IntPtr kCFProxyHostNameKey;

	private static IntPtr kCFProxyPasswordKey;

	private static IntPtr kCFProxyPortNumberKey;

	private static IntPtr kCFProxyTypeKey;

	private static IntPtr kCFProxyUsernameKey;

	private static IntPtr kCFProxyTypeAutoConfigurationURL;

	private static IntPtr kCFProxyTypeAutoConfigurationJavaScript;

	private static IntPtr kCFProxyTypeFTP;

	private static IntPtr kCFProxyTypeHTTP;

	private static IntPtr kCFProxyTypeHTTPS;

	private static IntPtr kCFProxyTypeSOCKS;

	private CFDictionary settings;

	public IntPtr AutoConfigurationJavaScript => (IntPtr)0;

	public IntPtr AutoConfigurationUrl => (IntPtr)0;

	public string HostName => null;

	public string Password => null;

	public int Port => 0;

	public CFProxyType ProxyType => CFProxyType.None;

	public string Username => null;

	static CFProxy()
	{
	}

	internal CFProxy(CFDictionary settings)
	{
	}

	private static CFProxyType CFProxyTypeToEnum(IntPtr type)
	{
		return CFProxyType.None;
	}
}
