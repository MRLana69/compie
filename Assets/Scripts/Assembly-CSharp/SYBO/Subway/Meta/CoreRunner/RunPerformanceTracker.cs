namespace SYBO.Subway.Meta.CoreRunner
{
	public class RunPerformanceTracker
	{
		private int _samplesCapacity;

		private float[] _averageFpsSamples;

		private int _frameCount;

		private float _elapsedTime;

		private float _currentFps;

		private int _indexSample;

		private int _samplesCount;

		private float _fpsUpdateRate;

		public float AverageFps => 0f;

		public void Update(float time)
		{
		}

		public void Start()
		{
		}

		public void Stop()
		{
		}

		private void Reset()
		{
		}
	}
}
