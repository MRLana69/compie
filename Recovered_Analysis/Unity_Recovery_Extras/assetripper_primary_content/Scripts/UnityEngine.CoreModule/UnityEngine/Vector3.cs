using System;
using System.Runtime.CompilerServices;
using Unity.IL2CPP.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
[Il2CppEagerStaticClassConstruction]
[UnityEngine.Bindings.NativeType]
public struct Vector3 : IEquatable<Vector3>, IFormattable
{
	public const float kEpsilon = 1E-05f;

	public const float kEpsilonNormalSqrt = 1E-15f;

	public float x = 0f;

	public float y = 0f;

	public float z = 0f;

	private static readonly Vector3 zeroVector;

	private static readonly Vector3 oneVector;

	private static readonly Vector3 upVector;

	private static readonly Vector3 downVector;

	private static readonly Vector3 leftVector;

	private static readonly Vector3 rightVector;

	private static readonly Vector3 forwardVector;

	private static readonly Vector3 backVector;

	private static readonly Vector3 positiveInfinityVector;

	private static readonly Vector3 negativeInfinityVector;

	// C# has no syntax for parameterized property 'Item'.
	public float get_Item(int index)
	{
		return 0f;
	}

	public void set_Item(int index, float value)
	{
	}

	public Vector3 normalized => default;

	public float magnitude => 0f;

	public float sqrMagnitude => 0f;

	public static Vector3 zero => default;

	public static Vector3 one => default;

	public static Vector3 forward => default;

	public static Vector3 back => default;

	public static Vector3 up => default;

	public static Vector3 down => default;

	public static Vector3 left => default;

	public static Vector3 right => default;

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 Lerp(Vector3 a, Vector3 b, float t)
	{
		return default;
	}

	public static Vector3 MoveTowards(Vector3 current, Vector3 target, float maxDistanceDelta)
	{
		return default;
	}

	[ExcludeFromDocs]
	public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime)
	{
		return default;
	}

	public static Vector3 SmoothDamp(Vector3 current, Vector3 target, ref Vector3 currentVelocity, float smoothTime, float maxSpeed, float deltaTime)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3(float x, float y, float z)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public Vector3(float x, float y)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void Scale(Vector3 scale)
	{
	}

	public static Vector3 Cross(Vector3 lhs, Vector3 rhs)
	{
		return default;
	}

	public override int GetHashCode()
	{
		return 0;
	}

	public override bool Equals(object other)
	{
		return false;
	}

	public bool Equals(Vector3 other)
	{
		return false;
	}

	public static Vector3 Normalize(Vector3 value)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Dot(Vector3 lhs, Vector3 rhs)
	{
		return 0f;
	}

	public static Vector3 Project(Vector3 vector, Vector3 onNormal)
	{
		return default;
	}

	public static float Angle(Vector3 from, Vector3 to)
	{
		return 0f;
	}

	public static float Distance(Vector3 a, Vector3 b)
	{
		return 0f;
	}

	public static Vector3 ClampMagnitude(Vector3 vector, float maxLength)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static float Magnitude(Vector3 vector)
	{
		return 0f;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 Min(Vector3 lhs, Vector3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 Max(Vector3 lhs, Vector3 rhs)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 operator +(Vector3 a, Vector3 b)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 operator -(Vector3 a, Vector3 b)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 operator -(Vector3 a)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 operator *(Vector3 a, float d)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 operator *(float d, Vector3 a)
	{
		return default;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static Vector3 operator /(Vector3 a, float d)
	{
		return default;
	}

	public static bool operator ==(Vector3 lhs, Vector3 rhs)
	{
		return false;
	}

	public static bool operator !=(Vector3 lhs, Vector3 rhs)
	{
		return false;
	}

	public override string ToString()
	{
		return null;
	}

	public string ToString(string format, IFormatProvider formatProvider)
	{
		return null;
	}
}
