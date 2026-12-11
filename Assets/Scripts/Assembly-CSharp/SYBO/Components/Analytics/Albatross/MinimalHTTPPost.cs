using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Analytics.Albatross
{
	public class MinimalHTTPPost : PostAnalyticsProvider.IHTTPPostLayer
	{
		private MonoBehaviour _coroutineHost;

		private float _timeout;

		public MinimalHTTPPost(MonoBehaviour coroutineHost, float timeout = 60f)
		{
		}

		public void POST(string url, Dictionary<string, string> headers, byte[] bytes, Action<int, string, string> onFinish)
		{
		}

		private IEnumerator WaitForWWWRequest(string url, Dictionary<string, string> headers, byte[] bytes, Action<int, string, string> onFinish)
		{
			return null;
		}

		public static int GetResponseCode(WWW request)
		{
			return 0;
		}

		public static int ParseResponseCode(string statusLine)
		{
			return 0;
		}
	}
}
