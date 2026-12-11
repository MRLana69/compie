using System;
using UnityEngine;

namespace SYBO.Components.Logging
{
	[Serializable]
	public class LogCategorySettings
	{
		[HideInInspector]
		public string categoryText;

		[HideInInspector]
		public string categoryClassName;

		public bool pauseOnError;

		public bool pauseOnWarning;

		public int logLevel;

		public int hideStackLevel;

		public string messagePrefix;

		[HideInInspector]
		public bool hasInitializedMessagePrefix;
	}
}
