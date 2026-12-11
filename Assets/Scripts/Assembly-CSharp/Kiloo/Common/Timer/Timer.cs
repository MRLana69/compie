using System;

namespace Kiloo.Common.Timer
{
	public class Timer : BaseTimer
	{
		private double _currentInterval;

		private string _name;

		public Timer(float timerInterval, bool oneShot = false)
			: base(0f)
		{
		}

		public Timer()
			: base(0f)
		{
		}

		public void SetName(string name)
		{
		}

		public override void Start()
		{
		}

		public override void Stop()
		{
		}

		private void Update(float deltaTime)
		{
		}

		public static void ExecuteWithDelay(float delay, Action action)
		{
		}

		public static void ExecuteNextFrame(Action action)
		{
		}

		private static void Log(string message)
		{
		}
	}
}
