using System;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Networking;

namespace Kiloo.Common.HTTP.Internal
{
	internal class UnityRequest : Request
	{
		private AsyncOperation _sendAsyncOperation;

		private UnityWebRequest _unityWebRequest;

		public UnityRequest([NotNull] string method, [NotNull] Uri uri, [CanBeNull] byte[] bytes)
			: base(null, null, null)
		{
		}

		public override void PrepareFetchResponse()
		{
		}

		public override void FetchResponseAsync()
		{
		}

		public override void FetchResponse()
		{
		}

		private IEnumerator SendCoroutine()
		{
			return null;
		}

		private void SendUnityWebRequest()
		{
		}

		private IResponse CreateResponseFromUnityWebRequest()
		{
			return null;
		}

		private static void LogError(string msg)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
