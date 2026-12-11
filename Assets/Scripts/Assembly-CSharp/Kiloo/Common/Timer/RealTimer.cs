using System;

namespace Kiloo.Common.Timer
{
	public class RealTimer : BaseTimer
	{
		private DateTime _startStamp;

		public bool multiTrigger;

		public RealTimer(float timerInterval, bool oneShot = false)
			: base(0f)
		{
		}

		public RealTimer()
			: base(0f)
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

		protected virtual DateTime GetCurrentTime()
		{
			return default;
		}

		private static void Log(string message)
		{
		}
	}
}
