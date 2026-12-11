using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using SYBO.Core.Logging;

namespace SYBO.Subway.Meta
{
	public class ProfileSaveProcessor
	{
		[CompilerGenerated]
		private Action<ModelBase, bool> m_OnModelSaved;

		[CompilerGenerated]
		private Action<bool> m_OnRemoteSaved;

		private const RemoteWritePolicy DefaultPolicy = RemoteWritePolicy.BySavePoint;

		private ProfileLocalProvider _localProvider;

		private ProfileRemoteProvider _remoteProvider;

		private Log _logger;

		private List<ModelSaveRequest> _localQueue;

		private Dictionary<Type, bool> _localQueueMap;

		private ConcurrentQueue<ModelSaveRequest> _localConcurrentRingBuffer;

		private List<ProfileSaveRequest> _remoteQueue;

		private ConcurrentQueue<ProfileSaveRequest> _remoteConcurrentRingBuffer;

		private RemoteWritePolicy _remoteWritePolicy;

		private bool _isRemoteRequested;

		private bool _onFocus;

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

		public ProfileSaveProcessor(ProfileLocalProvider localProvider, ProfileRemoteProvider remoteProvider, Log logger)
		{
		}

		public void EnableIf(RemoteWritePolicy defaultPolicyIs, bool value)
		{
		}

		public void Update()
		{
		}

		private void CheckSaveQueue()
		{
		}

		private void CheckLocalBuffer()
		{
		}

		private void CheckRemoteBuffer()
		{
		}

		private void ExecuteRemoteSave(ProfileSaveRequest request)
		{
		}

		private void ExecuteLocalSave(ModelSaveRequest request)
		{
		}

		public void EnqueueLocalSave(ProfileModel profile, ModelBase model)
		{
		}

		private void EnqueueRemoteSave(ProfileModel model)
		{
		}

		public void ExecuteLocalSavePoint(ProfileModel profile)
		{
		}

		public void ExecuteRemoteSavePoint(ProfileModel profile)
		{
		}
	}
}
