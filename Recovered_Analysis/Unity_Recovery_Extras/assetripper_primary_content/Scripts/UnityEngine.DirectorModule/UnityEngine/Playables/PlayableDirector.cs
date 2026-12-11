using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.Playables;

[UnityEngine.Scripting.RequiredByNativeCode]
public class PlayableDirector : Behaviour
{
	[CompilerGenerated]
	private Action<PlayableDirector> played;

	[CompilerGenerated]
	private Action<PlayableDirector> paused;

	[CompilerGenerated]
	private Action<PlayableDirector> stopped;

	public DirectorWrapMode extrapolationMode => DirectorWrapMode.Hold;

	public PlayableAsset playableAsset => null;

	[UnityEngine.Bindings.NativeMethod]
	public Object GetGenericBinding(Object key)
	{
		return null;
	}

	private DirectorWrapMode GetWrapMode()
	{
		return DirectorWrapMode.Hold;
	}

	private ScriptableObject Internal_GetPlayableAsset()
	{
		return null;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void SendOnPlayableDirectorPlay()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void SendOnPlayableDirectorPause()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private void SendOnPlayableDirectorStop()
	{
	}
}
