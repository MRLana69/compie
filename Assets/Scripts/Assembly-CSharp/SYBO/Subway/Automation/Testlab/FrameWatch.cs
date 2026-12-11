using System.Diagnostics;

namespace SYBO.Subway.Automation.Testlab
{
	internal class FrameWatch
	{
		private Stopwatch _stopwatch;

		private int _totalFrames;

		private float _frameElapsedTime;

		private int[] _framesHolder;

		private int _minFPS;

		private int _maxFPS;

		private int _frameCount;

		private int _frameStepIndex;

		public int AverageFrameRate => 0;

		public int MinFrameRate => 0;

		public int MaxFrameRate => 0;

		public void Start()
		{
		}

		public void OnFrame()
		{
		}

		public void Stop()
		{
		}
	}
}
