namespace SYBO.Components.Utilities.Data
{
	public class DelayedTickTimer
	{
		private const float UnsetFloat = -1f;

		private float _targetFPS;

		private long _ticksLast;

		private long _ticksCurrent;

		private float _delayTarget;

		private float _deltaTime;

		public float TargetFPS
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float DeltaTime
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public DelayedTickTimer(float targetFPS)
		{
		}

		public bool Tick()
		{
			return false;
		}
	}
}
