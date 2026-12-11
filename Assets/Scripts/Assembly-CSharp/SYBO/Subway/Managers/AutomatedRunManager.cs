using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Subway.Managers
{
	public class AutomatedRunManager : SingletonMonoBehaviour<AutomatedRunManager>
	{
		public const string AutomatedRunFinishedFileName = "sybo_automated_run_finished.txt";

		[SerializeField]
		private int _gameAutoStartCount;

		[SerializeField]
		private int _gameAutoRestartDelay;

		[SerializeField]
		private int _gameAutoReviveCount;

		[SerializeField]
		private float _hitsEnabledDelayedSeconds;

		[SerializeField]
		private bool _enableBenchmarking;

		[SerializeField]
		private int _numberOfFakeEvents;

		[SerializeField]
		private float _flushDelay;

		[SerializeField]
		private bool _editorEnabledEventTesting;
	}
}
