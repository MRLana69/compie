using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Ionic.Zlib;
using JetBrains.Annotations;
using Kiloo.Common.Backend.Authentication;
using Kiloo.Common.HTTP;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.Backend.Cloud
{
	public sealed class CloudServer2 : ICloudServer
	{
		[UsedImplicitly]
		private class Metadata
		{
			public string sourceDescription;

			public string sourceInstallationId;

			public int dataVersion;

			public bool zipped;
		}

		[UsedImplicitly]
		private class RequestItem
		{
			public string name;

			public DateTime? lastModified;

			public int? size;

			public Dictionary<string, string> metadata;

			public byte[] data;
		}

		[UsedImplicitly]
		private class RequestObject
		{
			public List<RequestItem> items;
		}

		[UsedImplicitly]
		private class ResponseObject
		{
			public CloudSaveStatus status;

			public List<RequestItem> items;
		}

		public static class ErrorCodes
		{
			public const string CATEGORY = "CloudSave";

			public const int INTERNAL_ERROR = 3000;

			public const int INVALID_REQUEST = 3001;

			public const int TIMEOUT = 3002;

			public const int QUOTA_EXCEEDED = 3003;
		}

		private class Item : ICloudItem
		{
			private readonly RequestItem _requestItem;

			private readonly CloudUserData _cloudUserData;

			private readonly string _revision;

			private readonly string _sourceDescription;

			private readonly string _sourceInstallationId;

			private readonly int _dataVersion;

			private readonly bool _zipped;

			public string name => null;

			public string revision => null;

			public DateTime? lastModified => null;

			public bool isModified => false;

			public bool isOutOfDate => false;

			public string sourceDescription => null;

			public string sourceInstallationId => null;

			public int dataVersion => 0;

			public ICloudUserData userData => null;

			public Item(RequestItem requestItem)
			{
			}

			public Stream GetDataStream()
			{
				return null;
			}
		}

		private const string API_ROUTE = "api/v2/cloudsave";

		private static readonly DateTime _epoch;

		[NotNull]
		public Uri baseUri { get; private set; }

		[NotNull]
		public IKilooAuth kilooAuth { get; private set; }

		[NotNull]
		public IBsonSerializer bsonSerializer { get; private set; }

		public float timeout { get; set; }

		public int minimumSizeForCompression { get; set; }

		public Ionic.Zlib.CompressionLevel compressionLevel { get; set; }

		public string kilooTag => null;

		public CloudServer2([NotNull] Uri baseUri, [NotNull] IKilooAuth kilooAuth, [NotNull] IBsonSerializer bsonSerializer)
		{
		}

		public Coroutine ListItemsAsync(string forKilooTag, CloudServerRequestCompleteHandler<CloudServerResult> completeHandler)
		{
			return null;
		}

		public CloudServerResult ListItems(string forKilooTag)
		{
			return null;
		}

		public Coroutine UpdateItemsAsync(string forKilooTag, IEnumerable<ICloudItem> items, CloudServerRequestCompleteHandler<CloudServerResult> completeHandler)
		{
			return null;
		}

		public CloudServerResult UpdateItems(string forKilooTag, IEnumerable<ICloudItem> items)
		{
			return null;
		}

		public Coroutine CommitItemsAsync(string forKilooTag, IEnumerable<ICloudItem> items, CloudServerRequestCompleteHandler<CloudServerCommitResult> completeHandler)
		{
			return null;
		}

		public CloudServerCommitResult CommitItems(string forKilooTag, IEnumerable<ICloudItem> items)
		{
			return null;
		}

		[NotNull]
		private CloudServerResult ProcessCloudItemsResponse(IRequest request)
		{
			return null;
		}

		private IRequest PrepareListItemsRequest()
		{
			return null;
		}

		private static string ToRevision(DateTime? value)
		{
			return null;
		}

		private static DateTime? FromRevision(string value)
		{
			return null;
		}

		private static string EscapeName(string name)
		{
			return null;
		}

		private string BuildRefItemsQueryParameter(IEnumerable<ICloudItem> refItems)
		{
			return null;
		}

		private IRequest PrepareUpdateItemsRequest(IEnumerable<ICloudItem> refItems)
		{
			return null;
		}

		private IRequest PrepareCommitItemsRequest(IEnumerable<ICloudItem> items, out IDictionary<string, CloudServerCommitInfo> commitInfo)
		{
			commitInfo = null;
			return null;
		}

		private Dictionary<string, string> MakeMetadataDictionary(ICloudItem item, bool zipped)
		{
			return null;
		}

		private void CheckAuthentication(string expectedKilooTag)
		{
		}

		private Coroutine CheckAuthenticationAsync(string expectedKilooTag, Action<bool, string> completeHandler)
		{
			return null;
		}

		private IEnumerator CheckAuthenticationCoroutine(string expectedKilooTag, Action<bool, string> completeHandler)
		{
			return null;
		}

		private void CheckAuthenticationResult(string expectedKilooTag, bool isAuthenticated, Error error)
		{
		}

		private void CompleteCloudServerRequest<T>(string method, CloudServerRequestCompleteHandler<T> completeHandler, T result) where T : CloudServerResult
		{
		}

		private void CompleteListItemsWithError(CloudServerRequestCompleteHandler<CloudServerResult> completeHandler, string errorMessage)
		{
		}

		private void CompleteUpdateItemsWithError(CloudServerRequestCompleteHandler<CloudServerResult> completeHandler, string errorMessage)
		{
		}

		private void CompleteCommitItemsWithError(CloudServerRequestCompleteHandler<CloudServerCommitResult> completeHandler, string errorMessage)
		{
		}

		private IEnumerator ListItemsCoroutine(string forKilooTag, CloudServerRequestCompleteHandler<CloudServerResult> completeHandler)
		{
			return null;
		}

		private IEnumerator UpdateItemsCoroutine(string forKilooTag, IEnumerable<ICloudItem> items, CloudServerRequestCompleteHandler<CloudServerResult> completeHandler)
		{
			return null;
		}

		private IEnumerator CommitItemsCoroutine(string forKilooTag, IEnumerable<ICloudItem> items, CloudServerRequestCompleteHandler<CloudServerCommitResult> completeHandler)
		{
			return null;
		}

		private byte[] Zip(Stream data, out int inputCrc32, out int inputLength, out int outputLength)
		{
			inputCrc32 = default;
			inputLength = default;
			outputLength = default;
			return null;
		}

		private static void LogError(string msg)
		{
		}

		private static void LogResult(string method, CloudServerResult result)
		{
		}
	}
}
