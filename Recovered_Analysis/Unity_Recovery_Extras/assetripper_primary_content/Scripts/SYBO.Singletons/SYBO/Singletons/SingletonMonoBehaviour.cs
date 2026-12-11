using UnityEngine;

namespace SYBO.Singletons;

public abstract class SingletonMonoBehaviour<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T _instance;

	public static T Instance => null;

	protected virtual void Awake()
	{
	}

	protected virtual void OnApplicationQuit()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public abstract void Initialize();

	public abstract void InitializeForEditor();
}
