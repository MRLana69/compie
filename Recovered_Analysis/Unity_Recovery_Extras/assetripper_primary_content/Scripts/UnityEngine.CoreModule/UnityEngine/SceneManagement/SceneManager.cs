using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Events;
using UnityEngine.Scripting;

namespace UnityEngine.SceneManagement;

[UnityEngine.Scripting.RequiredByNativeCode]
public class SceneManager
{
	internal static bool s_AllowLoadScene;

	[CompilerGenerated]
	private static UnityAction<Scene, LoadSceneMode> m_sceneLoaded;

	[CompilerGenerated]
	private static UnityAction<Scene> m_sceneUnloaded;

	[CompilerGenerated]
	private static UnityAction<Scene, Scene> m_activeSceneChanged;

	public static int sceneCount
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	public static event UnityAction<Scene, LoadSceneMode> sceneLoaded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event UnityAction<Scene> sceneUnloaded
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static event UnityAction<Scene, Scene> activeSceneChanged
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	public static Scene GetActiveScene()
	{
		return default;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static bool SetActiveScene(Scene scene)
	{
		return false;
	}

	public static Scene GetSceneByName(string name)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeThrows]
	public static Scene GetSceneAt(int index)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeThrows]
	private static AsyncOperation UnloadSceneAsyncInternal(Scene scene, UnloadSceneOptions options)
	{
		return null;
	}

	private static AsyncOperation LoadSceneAsyncNameIndexInternal(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame)
	{
		return null;
	}

	private static AsyncOperation UnloadSceneNameIndexInternal(string sceneName, int sceneBuildIndex, bool immediately, UnloadSceneOptions options, out bool outSuccess)
	{
		outSuccess = default;
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static AsyncOperation LoadFirstScene_Internal(bool async)
	{
		return null;
	}

	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneMode mode)
	{
		return null;
	}

	public static AsyncOperation LoadSceneAsync(string sceneName, LoadSceneParameters parameters)
	{
		return null;
	}

	public static AsyncOperation UnloadSceneAsync(string sceneName)
	{
		return null;
	}

	public static AsyncOperation UnloadSceneAsync(Scene scene, UnloadSceneOptions options)
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void Internal_SceneLoaded(Scene scene, LoadSceneMode mode)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void Internal_SceneUnloaded(Scene scene)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void Internal_ActiveSceneChanged(Scene previousActiveScene, Scene newActiveScene)
	{
	}

	private static void GetActiveScene_Injected(out Scene ret)
	{
		ret = default;
	}

	private static bool SetActiveScene_Injected(ref Scene scene)
	{
		return false;
	}

	private static void GetSceneByName_Injected(string name, out Scene ret)
	{
		ret = default;
	}

	private static void GetSceneAt_Injected(int index, out Scene ret)
	{
		ret = default;
	}

	private static AsyncOperation UnloadSceneAsyncInternal_Injected(ref Scene scene, UnloadSceneOptions options)
	{
		return null;
	}
}
