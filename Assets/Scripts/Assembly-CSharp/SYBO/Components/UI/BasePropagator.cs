using UnityEngine;

namespace SYBO.Components.UI
{
	public abstract class BasePropagator<T> : RootPropagator where T : Component
	{
		[SerializeField]
		protected T[] _members;

		protected abstract bool HasPropertiesChanged { get; }

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}

		protected abstract void Sync();
	}
}
