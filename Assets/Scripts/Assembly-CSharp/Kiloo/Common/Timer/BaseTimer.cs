using System;
using System.Runtime.CompilerServices;

namespace Kiloo.Common.Timer
{
	public abstract class BaseTimer
	{
		protected readonly bool singleShot;

		protected bool _running;

		[CompilerGenerated]
		private Action m_intervalElapsed;

		public float interval { protected get; set; }

		public bool isRunning => false;

		public event Action intervalElapsed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		protected BaseTimer(float timerInterval, bool oneShot = false)
		{
		}

		public BaseTimer()
		{
		}

		public abstract void Start();

		public abstract void Stop();

		protected void TriggerIntervalElapsed()
		{
		}
	}
}
