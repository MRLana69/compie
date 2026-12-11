using System;
using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Video;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct VideoClipPlayable : IPlayable, IEquatable<VideoClipPlayable>
{
	private PlayableHandle m_Handle;

	public PlayableHandle GetHandle()
	{
		return default;
	}

	public bool Equals(VideoClipPlayable other)
	{
		return false;
	}
}
