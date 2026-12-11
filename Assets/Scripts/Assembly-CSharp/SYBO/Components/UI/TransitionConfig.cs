using UnityEngine;

namespace SYBO.Components.UI
{
	public abstract class TransitionConfig : ScriptableObject
	{
		[SerializeField]
		private float _offset;

		public float Offset => 0f;

		public abstract Transition GetShowTransition();

		public abstract Transition GetHideTransition();
	}
}
