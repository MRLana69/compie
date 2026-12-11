using System.Diagnostics;
using SYBO.Common.Benchmarking.Utility;
using UnityEngine;

namespace SYBO.Subway.Benchmarking
{
	public class FramerateTracker
	{
		private const float MillisecondsToSeconds = 0.001f;

		private Stopwatch _stopWatch;

		private float _framesRendered;

		private GameObject _updater;

		private FirstMonobehaviour _first;

		private LastMonobehaviour _last;

		private float _totalScriptTime;

		private float _totalRenderTime;

		private float _totalPhysicsTime;

		private float _scriptStartTime;

		private float _renderStartTime;

		private float _physicsStartTime;

		private bool _paused;

		private bool _skipFrame;

		private bool _maxFrametimeSamplingEnabled;

		private float _maxFrameTimeSampleInterval;

		private long _lastFrameStartTicks;

		private float[] _samples;

		private int _currentSampleIndex;

		private float _currentSampleInterval;

		private float _currentSampleMaxTime;

		public long ElapsedMilliseconds => 0L;

		public bool IsTracking => false;

		public float MaxFrameTime => 0f;

		public FramerateTracker(float maxFrameTimeSampleRange, int maxFrametimeSampleCount)
		{
		}

		public void StartTracking()
		{
		}

		public void EndTracking()
		{
		}

		public void Reset()
		{
		}

		private void ResetFrameTimes()
		{
		}

		public void TogglePause(bool paused)
		{
		}

		public float GetFramerate()
		{
			return 0f;
		}

		public float GetPotentialFramerate()
		{
			return 0f;
		}

		private void FirstMonobehaviour_OnOnApplicationPause(bool paused)
		{
		}

		private void FirstMonobehaviour_OnFixedUpdate()
		{
		}

		private void LastMonobehaviour_OnYieldFixedUpdate()
		{
		}

		private void FirstMonobehaviour_OnOnGUI()
		{
		}

		private void LastMonobehaviour_OnLateUpdate()
		{
		}

		private void FirstMonobehaviour_OnUpdate()
		{
		}
	}
}
