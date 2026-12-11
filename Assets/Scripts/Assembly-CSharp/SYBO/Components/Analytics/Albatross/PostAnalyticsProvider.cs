using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace SYBO.Components.Analytics.Albatross
{
	public class PostAnalyticsProvider : IPostAnalytics
	{
		public interface IHTTPPostLayer
		{
			void POST(string url, Dictionary<string, string> headers, byte[] bytes, Action<int, string, string> onFinish);
		}

		private const string AUTH_FORMAT = "{0} {1}\n{2}";

		private const bool CompressContent = true;

		private string _baseURL;

		private string _applicationId;

		private string _userAgentString;

		private string _apiVersion;

		private HMACSHA1 _hmac;

		private IHTTPPostLayer _httpLayer;

		string IPostAnalytics.BaseURL
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public PostAnalyticsProvider(string baseUrl, string applicationId, string apiVersion, string userAgentString, byte[] key, IHTTPPostLayer httpLayer)
		{
		}

		public void PostAnalyticsEvents(byte[] analyticsJsonBytes, int uncompressedLength, string uncompressedMD5Hash, Action<ProcessAnalyticsEventsResponse> onFinished)
		{
		}

		private Dictionary<string, string> GenerateHeaders(string method, string uri, string uncompressedMD5Hash, bool gzipData)
		{
			return null;
		}
	}
}
