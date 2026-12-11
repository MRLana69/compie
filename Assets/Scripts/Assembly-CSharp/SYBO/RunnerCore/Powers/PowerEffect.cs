using UnityEngine;

namespace SYBO.RunnerCore.Powers
{
	public abstract class PowerEffect : MonoBehaviour
	{
		public Power Owner { get; private set; }

		public void Initialize(Power owner)
		{
		}

		public virtual void OnInitialized()
		{
		}

		public virtual void OnDestroyed()
		{
		}

		public virtual void OnUpdated()
		{
		}

		public virtual void OnActivated()
		{
		}

		public virtual void OnDeactivated()
		{
		}
	}
}
