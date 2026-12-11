using JetBrains.Annotations;
using UnityEngine;

namespace UnityUtilities
{
	public class PersistentSingletonMonoBehaviour<TSubclass> : MonoBehaviour where TSubclass : PersistentSingletonMonoBehaviour<TSubclass>
	{
		private static TSubclass _instance;

		private bool _skipOnLevelWasLoaded;

		public static TSubclass instance => null;

		protected bool instanceExists => false;

		[UsedImplicitly]
		private void Awake()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected virtual void Start()
		{
		}

		protected virtual void OnPersistentSingletonAwake()
		{
		}

		protected virtual void OnPersistentSingletonDestroyed()
		{
		}

		protected virtual void OnSceneSwitched()
		{
		}

		protected virtual void OnAwakeOrSwitch()
		{
		}
	}
}
