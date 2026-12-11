using System;
using System.Diagnostics;
using Kiloo.Common.Serialization;

namespace UnityCommon.Kiloo.Monetization.AdBridgeCommon.MethodInvokers
{
	public class IosObjectiveCObject
	{
		private KilooSerializer _kilooSerializer;

		private string _classPath;

		private Stopwatch _stopwatch;

		public IosObjectiveCObject(string classPath)
		{
		}

		private static void adBridgeMethodInvokerCreateAdBridge(string className)
		{
		}

		private static void adBridgeMethodInvokerCallMethodOnAdBridge(string className, string methodName)
		{
		}

		private static void adBridgeMethodInvokerCallMethodOnAdBridgeWithParams(string className, string methodName, string serializedParameters)
		{
		}

		private static IntPtr adBridgeMethodInvokerCallMethodOnAdBridgeWithReturnValue(string className, string methodName)
		{
			return (IntPtr)0;
		}

		private static IntPtr adBridgeMethodInvokerCallMethodOnAdBridgeWithReturnValueAndParams(string className, string methodName, string serializedParameters)
		{
			return (IntPtr)0;
		}

		public void Call(string methodName, params object[] parameters)
		{
		}

		public T Call<T>(string methodName, params object[] parameters)
		{
			return default;
		}
	}
}
