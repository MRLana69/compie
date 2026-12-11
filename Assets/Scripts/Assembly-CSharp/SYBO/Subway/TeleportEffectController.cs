using UnityEngine;

namespace SYBO.Subway
{
	public abstract class TeleportEffectController : MonoBehaviour
	{
		protected TeleportEffectState _teleportState;

		protected CharacterInfo Character { get; private set; }

		public virtual void Initialize(CharacterInfo characterInfo)
		{
		}

		public virtual void Cleanup()
		{
		}

		private void RegisterEvents()
		{
		}

		private void UnregisterEvents()
		{
		}

		public abstract void OnLaneChangingStarted(int direction);

		public abstract void OnLaneChangingFinished();
	}
}
