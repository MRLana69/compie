using UnityEngine;

namespace SYBO.Subway
{
	public abstract class MenuTeleportEffectController : MonoBehaviour
	{
		protected TeleportEffectState _teleportState;

		protected float _timer;

		[SerializeField]
		protected Renderer[] _hoverboardRenderers;

		[SerializeField]
		private bool _lookForHoverboardRenderers;

		protected MenuCharacter Character { get; private set; }

		protected virtual void Start()
		{
		}

		protected void EnableDisableRenderers(bool value)
		{
		}

		private void FindHoverboardsRenderers()
		{
		}

		public virtual void Initialize(MenuCharacter menuCharacter)
		{
		}

		protected void EnterState(TeleportEffectState teleportState)
		{
		}

		public abstract void Cleanup();

		public abstract void TeleportStart();

		public abstract void TeleportEnd();
	}
}
