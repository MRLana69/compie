using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public class GraphyFPSTracker : MonoBehaviour
	{
		private struct FPSSample
		{
			public float Time;

			public float CurrentFPS;

			public string ChunkName;

			public int RunNumber;
		}

		private enum FPSTrackMode
		{
			Default = 0,
			FromRunStart = 1,
			StopWhenPaused = 2
		}

		private const string CsvSeparator = ",";

		private const string NewLine = "\n";

		private const string RunSeparator = "#######################\n#######################\n";

		[SerializeField]
		private float _chunkNameRefreshRate;

		[SerializeField]
		private float _maxTrackInterval;

		[SerializeField]
		private float _sampleRate;

		[SerializeField]
		private FPSTrackMode _trackMode;

		[SerializeField]
		private BoolVariable _runPaused;

		private FPSSample[] _sampleData;

		private int _sampleIndex;

		private int _sampleCount;

		private float _sampleTimer;

		private string _currentChunkName;

		private float _chunkNameRefreshTimer;

		private float _trackTimer;

		private RouteGenerationSystem _routeSystem;

		private MainCharacterSystem _characterSystem;

		private int TotalRuns => 0;

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}

		private void RefreshChunkName()
		{
		}

		private void TakeSample()
		{
		}

		public string GetCsvReport()
		{
			return null;
		}
	}
}
