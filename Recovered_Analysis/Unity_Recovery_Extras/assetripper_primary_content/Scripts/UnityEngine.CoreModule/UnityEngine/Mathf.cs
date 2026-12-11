using System.Runtime.InteropServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;

namespace UnityEngine;

[StructLayout((LayoutKind)0, Size = 1)]
[Il2CppEagerStaticClassConstruction]
public struct Mathf
{
	public static readonly float Epsilon;

	[UnityEngine.Bindings.FreeFunction]
	public static int NextPowerOfTwo(int value)
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static float GammaToLinearSpace(float value)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static float LinearToGammaSpace(float value)
	{
		return 0f;
	}

	[UnityEngine.Bindings.FreeFunction]
	public static float PerlinNoise(float x, float y)
	{
		return 0f;
	}

	public static float Sin(float f)
	{
		return 0f;
	}

	public static float Cos(float f)
	{
		return 0f;
	}

	public static float Tan(float f)
	{
		return 0f;
	}

	public static float Atan(float f)
	{
		return 0f;
	}

	public static float Atan2(float y, float x)
	{
		return 0f;
	}

	public static float Sqrt(float f)
	{
		return 0f;
	}

	public static float Abs(float f)
	{
		return 0f;
	}

	public static int Abs(int value)
	{
		return 0;
	}

	public static float Min(float a, float b)
	{
		return 0f;
	}

	public static int Min(int a, int b)
	{
		return 0;
	}

	public static float Max(float a, float b)
	{
		return 0f;
	}

	public static int Max(int a, int b)
	{
		return 0;
	}

	public static float Pow(float f, float p)
	{
		return 0f;
	}

	public static float Exp(float power)
	{
		return 0f;
	}

	public static float Log(float f, float p)
	{
		return 0f;
	}

	public static float Log10(float f)
	{
		return 0f;
	}

	public static float Ceil(float f)
	{
		return 0f;
	}

	public static float Floor(float f)
	{
		return 0f;
	}

	public static float Round(float f)
	{
		return 0f;
	}

	public static int CeilToInt(float f)
	{
		return 0;
	}

	public static int FloorToInt(float f)
	{
		return 0;
	}

	public static int RoundToInt(float f)
	{
		return 0;
	}

	public static float Sign(float f)
	{
		return 0f;
	}

	public static float Clamp(float value, float min, float max)
	{
		return 0f;
	}

	public static int Clamp(int value, int min, int max)
	{
		return 0;
	}

	public static float Clamp01(float value)
	{
		return 0f;
	}

	public static float Lerp(float a, float b, float t)
	{
		return 0f;
	}

	public static float LerpUnclamped(float a, float b, float t)
	{
		return 0f;
	}

	public static float SmoothStep(float from, float to, float t)
	{
		return 0f;
	}

	public static bool Approximately(float a, float b)
	{
		return false;
	}

	[ExcludeFromDocs]
	public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime)
	{
		return 0f;
	}

	public static float SmoothDamp(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
	{
		return 0f;
	}

	[ExcludeFromDocs]
	public static float SmoothDampAngle(float current, float target, ref float currentVelocity, float smoothTime)
	{
		return 0f;
	}

	public static float SmoothDampAngle(float current, float target, ref float currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
	{
		return 0f;
	}

	public static float Repeat(float t, float length)
	{
		return 0f;
	}

	public static float PingPong(float t, float length)
	{
		return 0f;
	}

	public static float InverseLerp(float a, float b, float value)
	{
		return 0f;
	}

	public static float DeltaAngle(float current, float target)
	{
		return 0f;
	}
}
