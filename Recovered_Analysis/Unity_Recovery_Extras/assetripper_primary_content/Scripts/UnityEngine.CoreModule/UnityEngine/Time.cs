using UnityEngine.Bindings;

namespace UnityEngine;

public class Time
{
	[UnityEngine.Bindings.NativeProperty]
	public static float time => 0f;

	public static float deltaTime => 0f;

	public static float unscaledTime => 0f;

	public static float unscaledDeltaTime => 0f;

	public static float smoothDeltaTime => 0f;

	public static float timeScale
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public static int frameCount => 0;

	[UnityEngine.Bindings.NativeProperty]
	public static float realtimeSinceStartup => 0f;
}
