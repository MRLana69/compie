using System;
using System.Collections.Generic;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	[Serializable]
	public class SingletonMonoBehaviourManager : ScriptableObject
	{
		private static SingletonMonoBehaviourManager _instance;

		private List<SingletonMonoBehaviour> Singletons;

		public static SingletonMonoBehaviourManager Instance => null;

		public static bool IsInstantiated()
		{
			return false;
		}

		public int GetSingletonCount<T>() where T : SingletonMonoBehaviour
		{
			return 0;
		}

		public int GetSingletonCount()
		{
			return 0;
		}

		private void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		private static void CheckInstance()
		{
		}

		private void RemoveAnyNullOrMissing()
		{
		}

		internal SingletonMonoBehaviour FindSingleton(GameObject go)
		{
			return null;
		}

		public void LogSingletons()
		{
		}

		internal bool HasSingleton(GameObject go)
		{
			return false;
		}

		internal T FindSingleton<T>() where T : SingletonMonoBehaviour
		{
			return null;
		}

		internal bool HasSingleton<T>() where T : SingletonMonoBehaviour
		{
			return false;
		}

		private bool IsSingletonUniqueByType(SingletonMonoBehaviour singleton)
		{
			return false;
		}

		public void RegisterSingleton(SingletonMonoBehaviour singleton)
		{
		}

		public void UnregisterSingleton(SingletonMonoBehaviour singleton)
		{
		}

		public void UnregisterAndDestroySingleton(SingletonMonoBehaviour singleton)
		{
		}

		internal void DestroySingleton(SingletonMonoBehaviour singletonToDestroy)
		{
		}
	}
}
