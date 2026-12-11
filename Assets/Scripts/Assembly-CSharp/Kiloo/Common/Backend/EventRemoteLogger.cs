using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using SYBO.Components.Json;
using UnityEngine;

namespace Kiloo.Common.Backend
{
	public class EventRemoteLogger : IEventRemoteLogger, IEventLogger
	{
		private class Event
		{
			public string Name;

			public JsonDict Stats;

			public DateTime TimeStamp;
		}

		private class Session
		{
			public Guid SessionId;

			[UsedImplicitly]
			public string DeviceId;

			public DateTime StopTimeStamp;

			public List<Event> Events;

			public DateTime StartTimeStamp;

			public int Aborted;
		}

		private struct SessionFileInfo
		{
			public string File;

			public Guid SessionId;
		}

		[NotNull]
		public static readonly EventRemoteLogger instance;

		public bool isPartOfSample;

		public bool allowSending;

		public bool allowSaving;

		private const string FOLDER = "event_logs";

		private const string API_POST_EVENTS_ROUTE = "api/v2/log";

		private const int MAX_UNSENT_FILES = 25;

		private readonly TimeSpan _dataExpireTime;

		private Session _session;

		private byte[] _lastSavedData;

		private string _lastSavedFilename;

		private bool _didAddApplicationStateHandlers;

		private Uri _loggingServiceUri;

		private string _dataFolder;

		private int _maximumSessionPauseInSeconds;

		private bool _sendOnPause;

		private float _sendOnPauseMaximumSendTime;

		private float _sendOnPauseRequestTimeWindow;

		[CompilerGenerated]
		private Action m_onPauseOrQuit;

		[CompilerGenerated]
		private Action m_onResume;

		public bool isSending { get; private set; }

		public event Action onPauseOrQuit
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

		public event Action onResume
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

		private EventRemoteLogger()
		{
		}

		public void SetServiceInfo(Uri baseUri, int maximumSessionPauseInSeconds = 600)
		{
		}

		public void CheckSessionRemoval()
		{
		}

		private string GetSessionJSON()
		{
			return null;
		}

		public void LogEvent(string eventName, Dictionary<string, object> parameters = null)
		{
		}

		private JsonDict ConvertFromDictionary(Dictionary<string, object> dict)
		{
			return null;
		}

		public void Send(float maximumSendTime, float requestTimeWindow)
		{
		}

		public Coroutine SendAsync(Action onComplete = null)
		{
			return null;
		}

		public void SendOnPause(bool enable, float maximumSendTime = 3f, float requestTimeWindow = 2f)
		{
		}

		private void Save()
		{
		}

		private void StartSession()
		{
		}

		private void CleanAndSend()
		{
		}

		private void OnApplicationQuit()
		{
		}

		private void OnApplicationResume()
		{
		}

		private void OnApplicationPause()
		{
		}

		private IEnumerator SendCoroutine(Action onComplete)
		{
			return null;
		}

		private void CleanupOldUnsentFiles()
		{
		}

		private void LogError(string msg)
		{
		}

		private void LogWarning(string msg)
		{
		}

		private void Log(string msg)
		{
		}
	}
}
