using UnityCommon.Kiloo.Monetization.AdBridgeCommon.MethodInvokers;
using UnityEngine;

namespace Kiloo.Monetization.AdBridgeCommon
{
	public class AndroidMethodInvoker : IMethodInvoker
	{
		private AndroidJavaObject _platformBridge;

		public AndroidMethodInvoker(string javaBridgePath)
		{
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
