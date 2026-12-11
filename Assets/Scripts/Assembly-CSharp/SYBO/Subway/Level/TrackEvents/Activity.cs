using UnityEngine;

namespace SYBO.Subway.Level.TrackEvents
{
	public abstract class Activity : MonoBehaviour
	{
		protected bool _initialized;

		protected Transform _transform;

		protected bool _running;

		public bool Running => false;

		private void Start()
		{
		}

		private void Update()
		{
		}

		protected virtual void Initialize()
		{
		}

		protected void CheckInitialize()
		{
		}

		public virtual void Prepare(IActivityInitializer initializer)
		{
		}

		public void Run()
		{
		}

		public virtual void Stop()
		{
		}

		protected abstract void Execute();
	}
}
