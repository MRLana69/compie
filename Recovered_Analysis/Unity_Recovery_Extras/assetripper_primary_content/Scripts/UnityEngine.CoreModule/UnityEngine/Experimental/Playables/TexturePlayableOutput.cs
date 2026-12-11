using UnityEngine.Playables;
using UnityEngine.Scripting;

namespace UnityEngine.Experimental.Playables;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct TexturePlayableOutput : IPlayableOutput
{
	private PlayableOutputHandle m_Handle;

	public PlayableOutputHandle GetHandle()
	{
		return default;
	}
}
