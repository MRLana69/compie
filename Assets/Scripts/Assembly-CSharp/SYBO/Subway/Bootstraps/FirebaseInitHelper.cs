using System;
using System.Collections.Generic;
using Firebase;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	public class FirebaseInitHelper : MonoBehaviour
	{
		private readonly Dictionary<string, object> _defaults;

		public const string EXPERIMENT_KEY = "experiment";

		public const string VARIANT_KEY = "variant";

		public const string DEFAULT_EXPERIMENT = "default";

		public const string DEFAULT_VARIANT = "default";

		public static bool Initialized { get; private set; }

		public static bool RemoteConfigAvailable { get; private set; }

		public static DependencyStatus FirebaseStatus { get; private set; }

		public static void RequestToken(Action<string> onResponse)
		{
		}

		public static (string, string) GetExperimentFromRemoteConfig()
		{
			return default;
		}

		private void Start()
		{
		}

		private void InitFirebase()
		{
		}

		private void Application_LogLowMemory()
		{
		}

		private void Application_LogMessageReceived(string logString, string stackTrace, LogType type)
		{
		}

		public static bool IsFirebaseAvailable()
		{
			return false;
		}
	}
}
