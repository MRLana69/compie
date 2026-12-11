using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public sealed class AnimationState : TrackedReference
{
	public bool enabled
	{
		set
		{
		}
	}

	public float weight
	{
		set
		{
		}
	}

	public WrapMode wrapMode => WrapMode.Default;

	public float time
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float normalizedTime
	{
		set
		{
		}
	}

	public float speed
	{
		set
		{
		}
	}

	public float length => 0f;

	public AnimationClip clip => null;
}
