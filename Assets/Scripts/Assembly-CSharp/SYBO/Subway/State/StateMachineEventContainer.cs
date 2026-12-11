using System;
using System.Collections.Generic;
using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.State
{
	public class StateMachineEventContainer : MonoBehaviour
	{
		private class EventEntry
		{
			private EventChannel _eventChannel;

			private Action<EventChannel> _callback;

			public EventEntry(EventChannel eventChannel, Action<EventChannel> callback)
			{
			}

			private void OnEvent()
			{
			}

			public void Destroy()
			{
			}
		}

		public EventChannel PlayerStartedRun;

		public EventChannel GameStartedRun;

		public EventChannel CharacterDied;

		public EventChannel PlayerStartedRevive;

		public EventChannel PlayerStartedReviveAd;

		public EventChannel GameReviveAdWatchSuccess;

		public EventChannel GameReviveAdWatchFailure;

		public EventChannel GameCountdownStarted;

		public EventChannel PlayerRevived;

		public EventChannel GameUnpaused;

		public EventChannel PlayerPausedRun;

		public EventChannel PlayerUnpausedRun;

		public EventChannel GamedEndedRun;

		public EventChannel PlayerQuitRun;

		public EventChannel Initialized;

		public EventChannel StartBeingMoved;

		public EventChannel EndBeingMoved;

		public EventChannel PlayerGetCurrencyPause;

		public EventChannel PlayerGetCurrencyUnpause;

		public EventChannel InitializationFinishedEvent;

		public EventChannel RunPlayStateEntered;

		private Dictionary<EventChannel, int> _triggeredCount;

		private EventEntry[] _entries;

		private void Awake()
		{
		}

		private void OnEvent(EventChannel channel)
		{
		}

		private void OnDestroy()
		{
		}

		public bool HasTriggered(EventChannel channel)
		{
			return false;
		}

		public void ResetFrom<T>(IEnumerable<T> connections) where T : IStateMachineConnection
		{
		}
	}
}
