using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace SYBO.Components.Analytics
{
	public class AnalyticsManager
	{
		public static readonly string DefaultUserID;

		private bool _validUser;

		private bool _inFlush;

		private ProcessAnalyticsEventsResponse _lastFlushServerResponse;

		private bool _flushDelayed;

		private bool _retryOnTimeoutOr5xxError;

		private DateTime _deviceStartupTime;

		private string _userID;

		private string _gameVersion;

		private PersistentAnalyticsEventLog _eventLog;

		private ICoroutineHandler _coroutineHost;

		private static long _tickOffset;

		private static long _lastTick;

		[CompilerGenerated]
		private Action<string> m_OnEventPosted;

		[CompilerGenerated]
		private Action m_OnSendEventsChunkToServerStarted;

		[CompilerGenerated]
		private Action<ProcessAnalyticsEventsResponse> m_OnSendEventsChunkToServerFinished;

		public IPostAnalytics Endpoint { get; set; }

		public bool InFlush => false;

		public ProcessAnalyticsEventsResponse LastFlushServerResponse => ProcessAnalyticsEventsResponse.None;

		public bool HasValidUserID => false;

		public string GameVersion
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public event Action<string> OnEventPosted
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

		public event Action OnSendEventsChunkToServerStarted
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

		public event Action<ProcessAnalyticsEventsResponse> OnSendEventsChunkToServerFinished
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

		public AnalyticsManager(IPostAnalytics endpoint, PersistentAnalyticsEventLog eventLog, ICoroutineHandler coroutineHost)
		{
		}

		private string GetGameVersion()
		{
			return null;
		}

		public void Shutdown()
		{
		}

		public void PostEvent<T>(T eventData) where T : AnalyticsEvent
		{
		}

		public void SetUserID(string userID)
		{
		}

		public void ChangeUserID(string userID)
		{
		}

		public void Flush()
		{
		}

		private DateTime GetDeviceStartupTime()
		{
			return default;
		}

		public string GetUserID()
		{
			return null;
		}

		private void PostEvent(string eventJson)
		{
		}

		private void FlushInternal()
		{
		}

		private IEnumerator WaitForResult(AsyncRes res, Action<byte[], int, string> receiver)
		{
			return null;
		}

		private void HandleJsonChunk(byte[] eventsJson, int uncompressedChunkLength, string uncompressedMD5Hash)
		{
		}

		private void HandlePostAnalyticsReponse(ProcessAnalyticsEventsResponse response)
		{
		}

		public static long GetMsTicksSinceDeviceStartup()
		{
			return 0L;
		}
	}
}
