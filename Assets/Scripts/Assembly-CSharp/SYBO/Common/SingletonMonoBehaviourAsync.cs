using UnityEngine;

namespace SYBO.Common
{
	public class SingletonMonoBehaviourAsync<T> : MonoBehaviour where T : MonoBehaviour
	{
		private static bool _shuttingDown;

		private static T _instance;

		public static T Instance => null;

		private static bool HasExecuteInEditModeAttribute()
		{
			return false;
		}

		private static ExecuteInEditMode GetExecuteInEditModeAttributes()
		{
			return null;
		}

		protected virtual void Awake()
		{
		}

		protected virtual void OnApplicationQuit()
		{
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
