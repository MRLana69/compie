using System;

namespace Kiloo.Common.Timer
{
	public class FrameTimer : BaseTimer
	{
		private int _elapsedFrames;

		private int _framesToDelay;

		private FrameTimer(int framesToDelay, bool oneShot = false)
			: base(0f)
		{
		}

		public static void ExecuteWithDelay(int framesToDelay, Action action)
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
	}
}
