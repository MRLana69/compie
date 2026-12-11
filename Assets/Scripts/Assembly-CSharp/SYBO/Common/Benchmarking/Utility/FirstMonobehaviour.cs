using System;
using SYBO.Common.Utility;

namespace SYBO.Common.Benchmarking.Utility
{
	public class FirstMonobehaviour : SubscribableMonobehaviour
	{
		public Action OnOnGUI;

		public Action<bool> OnOnApplicationPause;

		private void Awake()
		{
		}

		private void OnGUI()
		{
		}

		private void OnApplicationPause(bool pause)
		{
		}
	}
}
