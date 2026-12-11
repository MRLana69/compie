using UnityEngine.Bindings;
using UnityEngine.Playables;

namespace UnityEngine.Animations;

public static class AnimationPlayableExtensions
{
	public static void SetAnimatedProperties<U>(this U playable, AnimationClip clip) where U : struct, IPlayable
	{
	}

	[UnityEngine.Bindings.NativeThrows]
	internal static void SetAnimatedPropertiesInternal(ref PlayableHandle playable, AnimationClip animatedProperties)
	{
	}
}
