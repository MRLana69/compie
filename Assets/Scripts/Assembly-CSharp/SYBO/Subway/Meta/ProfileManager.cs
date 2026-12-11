using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using SYBO.Auth.Meta;
using SYBO.Core.Logging;
using SYBO.Core.Storage;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta.Merger;

namespace SYBO.Subway.Meta
{
	public class ProfileManager
	{
		private const float OutOfFocusSaveTolerance = 3600f;

		[CompilerGenerated]
		private Action<ProfileModel> m_OnProfileLoaded;

		[CompilerGenerated]
		private Action<ProfileModel> m_OnProfileMerged;

		[CompilerGenerated]
		private Action<ModelBase> m_OnAnyModelChanged;

		[CompilerGenerated]
		private Action<ModelBase, bool> m_OnModelSaved;

		[CompilerGenerated]
		private Action<bool> m_OnRemoteSaved;

		private ProfilePrioritizedProvider _prioritizedLocalProvider;

		private ProfileLocalProvider _localProvider;

		private ProfileLegacyLocalProvider _legacyLocalProvider;

		private ProfileKilooLocalProvider _kilooLocalProvider;

		private ProfileRemoteProvider _remoteProvider;

		private ProfileSaveProcessor _saveProcessor;

		private FileStorage _storage;

		private Log _logger;

		private ProfileSerializer _serializer;

		private ProfileHash _hash;

		public ProfileModel Current;

		public ProfileModel LastRemote;

		private ProfileProvider _preparedLocalProvider;

		private float _outOfFocusTime;

		private CancellationTokenSource _focusOutSyncToken;

		private ModelMigrators _modelMigrator;

		private ProfileLegacyModelMigrator _legacyModelMigrator;

		private ModelMergers _modelMergers;

		private ModelPatchers _modelPatchers;

		private NewProfileCreatedDataEvent _newProfileAnalyticsEvent;

		private bool _isSetup;

		public event Action<ProfileModel> OnProfileLoaded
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

		public event Action<ProfileModel> OnProfileMerged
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

		public event Action<ModelBase> OnAnyModelChanged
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

		public event Action<ModelBase, bool> OnModelSaved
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

		public event Action<bool> OnRemoteSaved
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

		public void Setup()
		{
		}

		private void OnAnyModelSavedResult(ModelBase model, bool result)
		{
		}

		private void OnRemoteSavedResult(bool result)
		{
		}

		private void OnAppQuit()
		{
		}

		private void OnAppFocusChanged(bool onFocus)
		{
		}

		public bool IsLocalPrepared()
		{
			return false;
		}

		public bool IsRemotePrepared()
		{
			return false;
		}

		public Task<string> GenerateRemoteData(ProfileModel profile, CancellationToken ct)
		{
			return null;
		}

		public Task<ProfileModel> GenerateRemoteProfile(int version, string data, CancellationToken ct)
		{
			return null;
		}

		public Task LoadProfile(CancellationToken ct)
		{
			return null;
		}

		public Task<ProfileModel> LoadRemoteAndMigrate(CancellationToken ct)
		{
			return null;
		}

		public Task<bool> LoadRemoteMigrateAndMerge(CancellationToken ct)
		{
			return null;
		}

		public Task<ProfileModel> ApplyMigration(CancellationToken ct)
		{
			return null;
		}

		public void ApplyPatches(ProfileModel profile)
		{
		}

		public Task MergeRemoteIfNeeded(CancellationToken ct)
		{
			return null;
		}

		public void ConfigureAsNewProfile()
		{
		}

		public void SetActiveProfile(ProfileModel profile)
		{
		}

		private void StartListening()
		{
		}

		private void OnAuthProviderDisconnected(AuthProvider provider)
		{
		}

		private void OnAuthAllProvidersDisconnected()
		{
		}

		private void OnConsentChanged()
		{
		}

		private void OnBootstrapCompleted()
		{
		}

		private void OnGameDataProcessed()
		{
		}

		public void NotifyProfileLoaded()
		{
		}

		private void OnModelChanged(ModelBase model)
		{
		}

		public void Update()
		{
		}

		public void NotifyProfileMerged()
		{
		}

		public Task<bool> TryToMerge(ProfileModel profile, CancellationToken ct)
		{
			return null;
		}

		public void EnableRemoteSave(bool value)
		{
		}

		public void ExecuteLocalSavePoint()
		{
		}

		public void ExecuteRemoteSavePoint()
		{
		}

		private ModelLocalStreamer AddDefault<TOutputModel>(Dictionary<Type, ModelLocalStreamer> streamers, int version, string path) where TOutputModel : ModelBase, new()
		{
			return null;
		}

		private void AddMigratedModel<TOutputModel, TOutdatedOutputModel>(Dictionary<Type, ModelLocalStreamer> streamers, int version, string path) where TOutputModel : ModelBase, new() where TOutdatedOutputModel : ModelBase, new()
		{
		}

		private void Merge(ProfileModel source, ProfileModel other, MergeGameSnapshot gameSnapshot)
		{
		}

		public void DeleteAll()
		{
		}

		public void DeleteLocal()
		{
		}

		public bool HasLocal()
		{
			return false;
		}

		public void DeleteKiloo()
		{
		}

		public bool HasKiloo()
		{
			return false;
		}

		public void DeleteLegacy()
		{
		}

		public bool HasLegacy()
		{
			return false;
		}

		public void ImportLatestFrom(string data)
		{
		}
	}
}
