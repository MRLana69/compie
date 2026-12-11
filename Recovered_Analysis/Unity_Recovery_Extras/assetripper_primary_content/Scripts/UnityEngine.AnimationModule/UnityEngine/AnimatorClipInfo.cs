using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public struct AnimatorClipInfo
{
	private int m_ClipInstanceID;

	private float m_Weight;

	public AnimationClip clip => null;

	public float weight => 0f;

	[UnityEngine.Bindings.FreeFunction]
	private static AnimationClip InstanceIDToAnimationClipPPtr(int instanceID)
	{
		return null;
	}
}
