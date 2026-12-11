using UnityEngine;

namespace SYBO.Components.UI
{
	internal abstract class ObjectState<T> where T : Object
	{
		[SerializeField]
		protected T _target;

		[SerializeField]
		protected bool _saved;

		public T Target
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public bool Saved => false;

		public virtual void Save()
		{
		}

		public virtual void Apply()
		{
		}
	}
}
