using UnityEngine.Bindings;
using UnityEngine.Playables;

namespace UnityEngine.Animations;

internal static class AnimationPlayableGraphExtensions
{
	[UnityEngine.Bindings.NativeThrows]
	internal static bool InternalCreateAnimationOutput(ref PlayableGraph graph, string name, out PlayableOutputHandle handle)
	{
		handle = default;
		return false;
	}
}
