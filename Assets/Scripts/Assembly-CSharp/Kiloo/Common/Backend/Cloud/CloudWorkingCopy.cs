using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using Kiloo.Common.Utility;
using UnityEngine;

namespace Kiloo.Common.Backend.Cloud
{
	public sealed class CloudWorkingCopy
	{
		private class CommitContext
		{
			public string method;

			public ICloudItem[] modifiedLocalItems;

			public CloudServerCommitResult result;
		}

		private class Conflict : ICloudConflict
		{
			public string name => null;

			public ICloudItem mine { get; private set; }

			public ICloudItem theirs { get; private set; }

			public ICloudItem resolution { get; private set; }

			public CloudConflictResolution resolveMethod { get; private set; }

			public Conflict([NotNull] ICloudItem mine, [NotNull] ICloudItem theirs)
			{
			}

			public void ResolveUsingMine()
			{
			}

			public void ResolveUsingTheirs()
			{
			}

			public void ResolveWith(byte[] data, ICloudUserData userData)
			{
			}
		}

		public delegate void CompleteHandler(bool success, string errorMessage);

		public delegate void SynchronizeCompleteHandler(bool updateSuccess, bool commitSuccess, string errorMessage);

		private class ItemUpdate
		{
			public ICloudItem item;

			public IFile file;

			public IFile tempFile;

			public IFile bakFile;

			public bool fileRenamedToBak;

			public bool tempFileRenamed;
		}

		private class ItemMetadata
		{
			public string revision { get; private set; }

			public DateTime? lastModified { get; private set; }

			public bool isOutOfDate { get; private set; }

			public bool isModified { get; private set; }

			public int serverDataVersion { get; private set; }

			public int pristineCrc32 { get; private set; }

			public Dictionary<string, string> userData { get; private set; }

			public ItemMetadata(string revision = null, DateTime? lastModified = null, bool isOutOfDate = false, bool isModified = false, int serverDataVersion = 0, int pristineCrc32 = 0, Dictionary<string, string> userData = null)
			{
			}

			public ItemMetadata(ICloudItem cloudItem, int pristineCrc32 = 0)
			{
			}

			[Pure]
			public ItemMetadata WithRevision(string newRevision)
			{
				return null;
			}

			[Pure]
			public ItemMetadata WithIsOutOfDate(bool newIsOutOfDate)
			{
				return null;
			}

			[Pure]
			public ItemMetadata WithIsModified(bool newIsModified)
			{
				return null;
			}

			[Pure]
			public ItemMetadata WithServerDataVersion(int newServerDataVersion)
			{
				return null;
			}

			[Pure]
			public ItemMetadata WithUserData(string key, string value)
			{
				return null;
			}

			[Pure]
			public ItemMetadata WithUserData(Dictionary<string, string> newUserData)
			{
				return null;
			}
		}

		private class LocalItem : ICloudItem
		{
			public delegate Stream GetDataStreamFunction(LocalItem localItem);

			private readonly GetDataStreamFunction _getDataStreamFunction;

			public string name { get; private set; }

			public string revision { get; private set; }

			public DateTime? lastModified { get; private set; }

			public bool isModified { get; private set; }

			public bool isOutOfDate { get; private set; }

			public string sourceDescription { get; private set; }

			public string sourceInstallationId { get; private set; }

			public int dataVersion { get; private set; }

			public ICloudUserData userData { get; private set; }

			public bool bytesAreSaved { get; private set; }

			public LocalItem(string name, string revision, DateTime? lastModified, bool isModified, bool isOutOfDate, string sourceDescription, string sourceInstallationId, int dataVersion, ICloudUserData userData, bool bytesAreSaved, GetDataStreamFunction getDataStreamFunction)
			{
			}

			public Stream GetDataStream()
			{
				return null;
			}
		}

		private class Metadata
		{
			public string kilooTag;

			public Dictionary<string, ItemMetadata> items;
		}

		private class UpdateContext
		{
			public string method;

			public CloudConflictResolver conflictResolver;

			public ICloudItem[] localItemsWithRevisionIds;

			public CloudServerResult result;

			public List<ICloudConflict> conflicts;

			public List<ICloudItem> saveItems;

			public List<CloudItemUpdatedArgs> itemUpdatedEventArgs;
		}

		private const string METADATA_FILE = ".cloudsave";

		private const string TEMP_SUFFIX = ".cloudtemp";

		private const string BAK_SUFFIX = ".cloudbak";

		private readonly ICloudServer _cloudServer;

		private readonly IDirectory _directory;

		private readonly ISerializer _serializer;

		private readonly string _installationId;

		private readonly int _dataVersion;

		private Metadata _meta;

		private bool _abortUpdate;

		private bool _abortSynchronize;

		private bool _isMetadataUpdating;

		private bool _isUpdating;

		private bool _isCommitting;

		private bool _isSynchronizing;

		[CompilerGenerated]
		private EventHandler<CloudItemUpdatedArgs> m_itemUpdated;

		public bool operationInProcess => false;

		public bool isModified => false;

		public bool isOutOfDate => false;

		public bool isIncompatible => false;

		public bool isAccountMismatch => false;

		public string kilooTag => null;

		public string sourceDescription { get; set; }

		public event EventHandler<CloudItemUpdatedArgs> itemUpdated
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		public CloudWorkingCopy(int dataVersion, [NotNull] ICloudServer cloudServer, [NotNull] IDirectory directory, [NotNull] ISerializer serializer, string installationId = null)
		{
		}

		public static void DeleteWorkingCopy([NotNull] IDirectory directory)
		{
		}

		public void Add(string file)
		{
		}

		private bool InternalAdd(string file)
		{
			return false;
		}

		public void SetUserData(string file, string key, string value)
		{
		}

		public void SetUserData(string file, Dictionary<string, string> userData)
		{
		}

		public void SetUserData(string file, ICloudUserData userData)
		{
		}

		public bool IsFileAdded(string file)
		{
			return false;
		}

		public ICloudItem[] GetItems()
		{
			return null;
		}

		public ICloudItem GetItem(string file)
		{
			return null;
		}

		public string GetFile(ICloudItem item)
		{
			return null;
		}

		public string[] GetFiles()
		{
			return null;
		}

		public void Clear(bool keepFiles = false)
		{
		}

		public void ResetFile(string file)
		{
		}

		public void RefreshIsModified()
		{
		}

		public void ScanForLocalModifications()
		{
		}

		public Coroutine UpdateAsync(CloudConflictResolver conflictResolver, CompleteHandler completeHandler = null)
		{
			return null;
		}

		public void Update(CloudConflictResolver conflictResolver)
		{
		}

		public Coroutine CommitAsync(CompleteHandler completeHandler = null)
		{
			return null;
		}

		public void Commit()
		{
		}

		public Coroutine UpdateMetadataAsync(CompleteHandler completeHandler = null)
		{
			return null;
		}

		public void UpdateMetadata()
		{
		}

		public Coroutine SynchronizeAsync(CloudConflictResolver conflictResolver, SynchronizeCompleteHandler completeHandler = null)
		{
			return null;
		}

		public void Synchronize(CloudConflictResolver conflictResolver)
		{
		}

		public void Abort()
		{
		}

		private void LoadWorkingCopy()
		{
		}

		private void SaveWorkingCopy()
		{
		}

		private Stream OpenLocalItemFile(LocalItem item)
		{
			return null;
		}

		private LocalItem GetLocalItem(string name)
		{
			return null;
		}

		[CanBeNull]
		private ItemMetadata GetItemMetadata(string name)
		{
			return null;
		}

		private void RaiseItemUpdatedWithArgs(List<CloudItemUpdatedArgs> args)
		{
		}

		[NotNull]
		private UpdateContext PrepareUpdateContext(string method, CloudConflictResolver conflictResolver)
		{
			return null;
		}

		private void ProcessUpdateResult(UpdateContext context)
		{
		}

		private void ApplyUpdate(UpdateContext context)
		{
		}

		private void BeginUpdate()
		{
		}

		private void EndUpdate()
		{
		}

		private void EndUpdateWithError(string message, CompleteHandler completeHandler)
		{
		}

		private void EndUpdateWithSuccess(CompleteHandler completeHandler)
		{
		}

		private IEnumerator UpdateCoroutine(CloudConflictResolver conflictResolver, CompleteHandler completeHandler)
		{
			return null;
		}

		[NotNull]
		private CommitContext PrepareCommitContext(string method)
		{
			return null;
		}

		private void ProcessCommitResult(CommitContext context)
		{
		}

		private void BeginCommit()
		{
		}

		private void EndCommit()
		{
		}

		private void EndCommitWithError(string message, CompleteHandler completeHandler)
		{
		}

		private void EndCommitWithSuccess(CompleteHandler completeHandler)
		{
		}

		private IEnumerator CommitCoroutine(CompleteHandler completeHandler)
		{
			return null;
		}

		[NotNull]
		private CommitContext PrepareUpdateMetadataContext(string method)
		{
			return null;
		}

		private void BeginUpdateMetadata()
		{
		}

		private void EndUpdateMetadata()
		{
		}

		private void EndUpdateMetadataWithError(string message, CompleteHandler completeHandler)
		{
		}

		private void EndUpdateMetadataWithSuccess(CompleteHandler completeHandler)
		{
		}

		private IEnumerator UpdateMetadataCoroutine(CompleteHandler completeHandler)
		{
			return null;
		}

		private void BeginSynchronize()
		{
		}

		private void EndSynchronize()
		{
		}

		private void EndSynchronizeWithError(bool updateSuccess, string message, SynchronizeCompleteHandler completeHandler)
		{
		}

		private void EndSynchronizeWithSuccess(SynchronizeCompleteHandler completeHandler)
		{
		}

		private IEnumerator SynchronizeCoroutine(CloudConflictResolver conflictResolver, SynchronizeCompleteHandler completeHandler)
		{
			return null;
		}

		private int SaveItemData(ICloudItem item, IFile file, bool calclulateCrc32)
		{
			return 0;
		}

		private static void LogError(string msg)
		{
		}

		private static void LogEach<T>(IEnumerable<T> items, Action<T> logMethod)
		{
		}

		private static void Log(string msg)
		{
		}
	}
}
