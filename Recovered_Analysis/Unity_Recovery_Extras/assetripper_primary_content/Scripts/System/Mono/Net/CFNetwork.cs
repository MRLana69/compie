using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;

namespace Mono.Net;

internal static class CFNetwork
{
	private class GetProxyData : IDisposable
	{
		public IntPtr script;

		public IntPtr targetUri;

		public IntPtr error;

		public IntPtr result;

		public ManualResetEvent evt;

		public void Dispose()
		{
		}
	}

	private delegate void CFProxyAutoConfigurationResultCallback(IntPtr client, IntPtr proxyList, IntPtr error);

	private class CFWebProxy : IWebProxy
	{
		private ICredentials credentials;

		private bool userSpecified;

		public ICredentials Credentials => null;

		private static Uri GetProxyUri(CFProxy proxy, out NetworkCredential credentials)
		{
			credentials = null;
			return null;
		}

		private static Uri GetProxyUriFromScript(IntPtr script, Uri targetUri, out NetworkCredential credentials)
		{
			credentials = null;
			return null;
		}

		private static Uri ExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, Uri targetUri, out NetworkCredential credentials)
		{
			credentials = null;
			return null;
		}

		private static Uri SelectProxy(CFProxy[] proxies, Uri targetUri, out NetworkCredential credentials)
		{
			credentials = null;
			return null;
		}

		public Uri GetProxy(Uri targetUri)
		{
			return null;
		}

		public bool IsBypassed(Uri targetUri)
		{
			return false;
		}
	}

	private static object lock_obj;

	private static Queue<GetProxyData> get_proxy_queue;

	private static AutoResetEvent proxy_event;

	[PreserveSig]
	private static extern IntPtr CFNetworkCopyProxiesForAutoConfigurationScriptSequential(IntPtr proxyAutoConfigurationScript, IntPtr targetURL, out IntPtr error);

	[PreserveSig]
	private static extern IntPtr CFNetworkExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, IntPtr targetURL, CFProxyAutoConfigurationResultCallback cb, ref CFStreamClientContext clientContext);

	private static void CFNetworkCopyProxiesForAutoConfigurationScriptThread()
	{
	}

	private static IntPtr CFNetworkCopyProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, IntPtr targetURL, out IntPtr error)
	{
		error = default;
		return (IntPtr)0;
	}

	private static CFArray CopyProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, CFUrl targetURL)
	{
		return null;
	}

	public static CFProxy[] GetProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, CFUrl targetURL)
	{
		return null;
	}

	public static CFProxy[] GetProxiesForAutoConfigurationScript(IntPtr proxyAutoConfigurationScript, Uri targetUri)
	{
		return null;
	}

	public static CFProxy[] ExecuteProxyAutoConfigurationURL(IntPtr proxyAutoConfigURL, Uri targetURL)
	{
		return null;
	}

	[PreserveSig]
	private static extern IntPtr CFNetworkCopyProxiesForURL(IntPtr url, IntPtr proxySettings);

	private static CFArray CopyProxiesForURL(CFUrl url, CFDictionary proxySettings)
	{
		return null;
	}

	public static CFProxy[] GetProxiesForURL(CFUrl url, CFProxySettings proxySettings)
	{
		return null;
	}

	public static CFProxy[] GetProxiesForUri(Uri uri, CFProxySettings proxySettings)
	{
		return null;
	}

	[PreserveSig]
	private static extern IntPtr CFNetworkCopySystemProxySettings();

	public static CFProxySettings GetSystemProxySettings()
	{
		return null;
	}

	public static IWebProxy GetDefaultProxy()
	{
		return null;
	}
}
