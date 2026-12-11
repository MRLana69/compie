using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.UsedByNativeCode]
public struct PlayableGraph
{
	internal IntPtr m_Handle;

	internal uint m_Version;

	public bool Connect<U, V>(U source, int sourceOutputPort, V destination, int destinationInputPort) where U : struct, IPlayable where V : struct, IPlayable
	{
		return false;
	}

	public void DestroyPlayable<U>(U playable) where U : struct, IPlayable
	{
	}

	public static PlayableGraph Create()
	{
		return default;
	}

	public static PlayableGraph Create(string name)
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Destroy()
	{
	}

	public bool IsValid()
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void Play()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public int GetPlayableCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal PlayableHandle CreatePlayableHandle()
	{
		return default;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal bool CreateScriptOutputInternal(string name, out PlayableOutputHandle handle)
	{
		handle = default;
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private bool ConnectInternal(PlayableHandle source, int sourceOutputPort, PlayableHandle destination, int destinationInputPort)
	{
		return false;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void DestroyPlayableInternal(PlayableHandle playable)
	{
	}

	private static void Create_Injected(string name, out PlayableGraph ret)
	{
		ret = default;
	}

	private static void Destroy_Injected(ref PlayableGraph _unity_self)
	{
	}

	private static bool IsValid_Injected(ref PlayableGraph _unity_self)
	{
		return false;
	}

	private static void Play_Injected(ref PlayableGraph _unity_self)
	{
	}

	private static int GetPlayableCount_Injected(ref PlayableGraph _unity_self)
	{
		return 0;
	}

	private static void CreatePlayableHandle_Injected(ref PlayableGraph _unity_self, out PlayableHandle ret)
	{
		ret = default;
	}

	private static bool CreateScriptOutputInternal_Injected(ref PlayableGraph _unity_self, string name, out PlayableOutputHandle handle)
	{
		handle = default;
		return false;
	}

	private static bool ConnectInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle source, int sourceOutputPort, ref PlayableHandle destination, int destinationInputPort)
	{
		return false;
	}

	private static void DestroyPlayableInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle playable)
	{
	}
}
