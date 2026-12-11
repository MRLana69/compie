using System;
using UnityEngine;

namespace SYBO.Components.Utilities
{
	public abstract class SingletonMonoBehaviour : MonoBehaviour
	{
		public static string LogCategoryName;

		public int ID => 0;

		public bool IsDestroyed { get; internal set; }

		public virtual bool IsSavedInHierarchy
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static bool IsShuttingDown => false;

		public abstract SingletonMonoBehaviour GetInstance();

		public static GameObject InstantiateGameObjectFromPath(string path)
		{
			return null;
		}

		public static void LogFormat(int level, string format, params object[] args)
		{
		}

		public static void LogWarningFormat(string format, params object[] args)
		{
		}

		public static void LogErrorFormat(string format, params object[] args)
		{
		}
	}
	public abstract class SingletonMonoBehaviour<T> : SingletonMonoBehaviour where T : SingletonMonoBehaviour<T>
	{
		private bool _isSingletonInitialized;

		private bool _isSingletonInitializing;

		private static PrefabPathAttribute _attribute;

		private static T _instance;

		internal bool IsInitialized
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public static T Instance
		{
			get
			{
				return null;
			}
			protected set
			{
			}
		}

		public override SingletonMonoBehaviour GetInstance()
		{
			return null;
		}

		public static T Instantiate()
		{
			return null;
		}

		protected void Awake()
		{
		}

		protected T BaseInitialization()
		{
			return null;
		}

		private void Initialization()
		{
		}

		protected virtual void SubclassInitialize()
		{
		}

		public static T InstantiateFromPath(string path)
		{
			return null;
		}

		public void DestroyNewMeOrOldInstance(SingletonMonoBehaviour<T> newSingleton, SingletonMonoBehaviour<T> oldSingleton)
		{
		}

		protected virtual void OnDestroy()
		{
		}

		protected static object Construct(Type type)
		{
			return null;
		}

		public static bool IsInstantiated()
		{
			return false;
		}

		public static bool HasExecuteInEditModeAttribute()
		{
			return false;
		}

		public static ExecuteInEditMode GetExecuteInEditModeAttributes()
		{
			return null;
		}

		public static bool HasPrefabPathAttribute()
		{
			return false;
		}

		public static PrefabPathAttribute GetPrefabPathAttribute()
		{
			return null;
		}

		public override string ToString()
		{
			return null;
		}

		public override bool Equals(object obj)
		{
			return false;
		}

		public override int GetHashCode()
		{
			return 0;
		}
	}
}
