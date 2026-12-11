using UnityEngine.Bindings;

namespace UnityEngine;

public class Motion : Object
{
	private readonly bool isAnimatorMotion;

	public bool isLooping
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool isHumanMotion
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	protected Motion()
	{
	}
}
