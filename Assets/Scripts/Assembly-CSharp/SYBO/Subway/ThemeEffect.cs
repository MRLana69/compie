using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway
{
	public abstract class ThemeEffect : CacheBehavior
	{
		[SerializeField]
		private bool _runOnly;

		[SerializeField]
		private bool _toggleable;

		[SerializeField]
		private EventChannel _disableEvent;

		[SerializeField]
		private EventChannel _enableEvent;

		public virtual void OnEnable()
		{
		}

		public virtual void OnDisable()
		{
		}

		public abstract void Initialize(Transform root);

		public abstract void Play();

		public abstract void Stop();

		public abstract void UpdateEffect();
	}
}
