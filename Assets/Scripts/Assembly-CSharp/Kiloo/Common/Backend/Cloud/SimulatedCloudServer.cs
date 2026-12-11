using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.Backend.Cloud
{
	public sealed class SimulatedCloudServer : ICloudServer
	{
		private class Metadata
		{
			public string revision;

			public DateTime? lastModified;

			public string sourceDescription;

			public string sourceInstallationId;

			public int dataVersion;

			public Dictionary<string, string> userdata;
		}

		private class Item : ICloudItem
		{
			public delegate byte[] GetBytesFunction(string name);

			private readonly GetBytesFunction _getBytesFunction;

			public string name { get; private set; }

			public string revision { get; private set; }

			public DateTime? lastModified { get; private set; }

			public bool isModified => false;

			public bool isOutOfDate => false;

			public string sourceDescription { get; private set; }

			public string sourceInstallationId { get; private set; }

			public int dataVersion { get; private set; }

			public ICloudUserData userData { get; private set; }

			public Item(string name, string revision, DateTime? lastModified, string sourceDescription, string sourceInstallationId, int dataVersion, ICloudUserData userData, GetBytesFunction getBytesFunction)
			{
			}

			public Stream GetDataStream()
			{
				return null;
			}
		}

		private static SimulatedCloudServer _instance;

		public float simulatedLatency;

		public bool simulateError;

		private const string REPOSITORY_DIR = ".simulatedcloudserver";

		private const string METADATA_DIR = ".metadata";

		private readonly IDirectory _localDir;

		private readonly IDirectory _metadataDir;

		private Dictionary<string, Item> _items;

		private readonly IJsonSerializer _jsonSerializer;

		private static readonly DateTime _epoch;

		public static SimulatedCloudServer instance => null;

		public string kilooTag => null;

		private SimulatedCloudServer()
		{
		}

		public void Reload()
		{
		}

		public ICloudItem GetItem(string name)
		{
			return null;
		}

		public List<ICloudItem> GetItems()
		{
			return null;
		}

		public void SetItemLastModified(string name, DateTime lastModified)
		{
		}

		public void SetItemRevision(string name, string revision)
		{
		}

		public void SetItemSourceDescription(string name, string sourceDescription)
		{
		}

		public void SetItemSourceInstallationId(string name, string sourceInstallationId)
		{
		}

		public void SetItemDataVersion(string name, int dataVersion)
		{
		}

		public void SimulateNewRevision(string name)
		{
		}

		public void SimulateNewRevision(string name, byte[] bytes, string sourceDescription, string sourceInstallationId, int dataVersion, ICloudUserData userData)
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

		private CloudServerResult InternalListItems()
		{
			return null;
		}

		private IEnumerator ListItemsCoroutine(CloudServerRequestCompleteHandler<CloudServerResult> completeHandler)
		{
			return null;
		}

		private CloudServerResult InternalUpdateItems(IEnumerable<ICloudItem> items)
		{
			return null;
		}

		public static void DeleteServerDebug()
		{
		}

		private IEnumerator UpdateItemsCoroutine(IEnumerable<ICloudItem> items, CloudServerRequestCompleteHandler<CloudServerResult> completeHandler)
		{
			return null;
		}

		private static string ToRevision(DateTime? value)
		{
			return null;
		}

		private CloudServerCommitResult InternalCommitItems(IEnumerable<ICloudItem> items)
		{
			return null;
		}

		private IEnumerator CommitItemsCoroutine(IEnumerable<ICloudItem> items, CloudServerRequestCompleteHandler<CloudServerCommitResult> completeHandler)
		{
			return null;
		}

		private void LoadRepository()
		{
		}

		private ICloudItem[] GetStatusList()
		{
			return null;
		}

		private void SaveMetadata(Item item)
		{
		}

		private Item LoadMetadata(IFile file)
		{
			return null;
		}

		private byte[] LoadItem(string name)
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
