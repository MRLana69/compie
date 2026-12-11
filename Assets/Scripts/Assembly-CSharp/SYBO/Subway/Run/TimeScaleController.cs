using UnityEngine;
using UnityEngine.Events;

namespace SYBO.Subway.Run
{
	public static class TimeScaleController
	{
		private static float _targetTimeScale;

		private static float _initialTimeScale;

		private static float _durationRemaining;

		private static float _totalDuration;

		private static bool _isScaling;

		private static UnityEvent _callback;

		private static float _currentTimeScale;

		private static bool _paused;

		private static AnimationCurve _animationCurve;

		public static void Start()
		{
		}

		public static void Reset()
		{
		}

		public static void Pause()
		{
		}

		public static void Resume()
		{
		}

		public static void Update(float deltaTime)
		{
		}

		public static void StartScaling(float target, float duration, UnityEvent callback = null, AnimationCurve animationCurve = null)
		{
		}
	}
}
