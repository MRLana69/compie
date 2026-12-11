using System.Collections.Generic;
using JetBrains.Annotations;
using UnityEngine;

namespace Kiloo.Common.Diagnostics
{
	public class Console : MonoBehaviour
	{
		private struct Log
		{
			public string message;

			public string stackTrace;

			public LogType type;
		}

		public KeyCode toggleKey;

		private List<Log> logs;

		private Vector2 scrollPosition;

		public bool show;

		private bool collapse;

		private static readonly Dictionary<LogType, Color> logTypeColors;

		private const int margin = 20;

		private Rect windowRect;

		private Rect titleBarRect;

		private GUIContent hideLabel;

		private GUIContent clearLabel;

		private GUIContent collapseLabel;

		[UsedImplicitly]
		private void OnEnable()
		{
		}

		[UsedImplicitly]
		private void OnDisable()
		{
		}

		[UsedImplicitly]
		private void Update()
		{
		}

		[UsedImplicitly]
		private void OnGUI()
		{
		}

		public void ConsoleWindow(int windowID)
		{
		}

		public void ConsoleView(bool showHideButton)
		{
		}

		private void HandleLog(string message, string stackTrace, LogType type)
		{
		}
	}
}
