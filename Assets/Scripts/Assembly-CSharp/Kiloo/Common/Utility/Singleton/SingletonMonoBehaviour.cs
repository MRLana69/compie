using UnityEngine;

namespace Kiloo.Common.Utility.Singleton
{
	public class SingletonMonoBehaviour<TSubclass> : MonoBehaviour where TSubclass : SingletonMonoBehaviour<TSubclass>
	{
		private static TSubclass _instance;

		public static TSubclass instance => null;

		public static TSubclass instanceOptional => null;

		private static void UpdateInstance(bool optional)
		{
		}

		protected virtual void OnDestroy()
		{
		}
	}
}
