using UnityCommon.Kiloo.Monetization.AdBridgeCommon.MethodInvokers;

namespace Kiloo.Monetization.AdBridgeCommon.MethodInvokers
{
	public class IosMethodInvoker : IMethodInvoker
	{
		private IosObjectiveCObject _platformBridge;

		public IosMethodInvoker(string classPath)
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
