using System.Collections.Generic;
using UnityEngine;

public class MathUtils
{
	public static float Distance(float x1, float y1, float z1, float x2, float y2, float z2, bool squared = true)
	{
		return 0f;
	}

	public static bool BlinkState(float time)
	{
		return false;
	}

	public static bool CirclePointOverlap(Vector2 p, Vector2 c, float radius)
	{
		return false;
	}

	public static bool LineCircleOverlap(Vector2 p1, Vector2 p2, Vector2 c_center, float c_radius)
	{
		return false;
	}

	public static bool InRange(int from, int to, int value)
	{
		return false;
	}

	public static bool InRange(float from, float to, float value)
	{
		return false;
	}

	public static float EaseOut(float t)
	{
		return 0f;
	}

	public static float EaseIn(float t)
	{
		return 0f;
	}

	public static float EaseIn(float a, float b, float t)
	{
		return 0f;
	}

	public static float CubicSCurve(float t)
	{
		return 0f;
	}

	public static float Berp(float start, float end, float t)
	{
		return 0f;
	}

	private static float SmootherStep(float from, float to, float t)
	{
		return 0f;
	}

	public static Vector3 QuadraticBezier(Vector3 p0, Vector3 p1, Vector3 p2, float t)
	{
		return default;
	}

	public static Vector3 CubicBezier(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
	{
		return default;
	}

	public static float CubicBezier(float p0, float p1, float p2, float p3, float t)
	{
		return 0f;
	}

	public static Vector3 HermiteInterpolate(float t, Vector3 p0, Vector3 m0, Vector3 p1, Vector3 m1)
	{
		return default;
	}

	public static float HermiteInterpolate(float t, float p0, float m0, float p1, float m1)
	{
		return 0f;
	}

	public static Vector3 HermiteDerivativeInterpolate(float t, Vector3 p0, Vector3 m0, Vector3 p1, Vector3 m1)
	{
		return default;
	}

	public static float HermiteDerivativeInterpolate(float t, float p0, float m0, float p1, float m1)
	{
		return 0f;
	}

	public static Vector3 QuadraticInterpolate(float t, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		return default;
	}

	public static Vector3 ThreePointSplineInterpolate(float t, Vector3 p0, Vector3 p1, Vector3 p2)
	{
		return default;
	}

	public static Vector3 CatmulRomDerivativeInterpolate(float t, Vector3 p0, float t0, Vector3 p1, float t1, Vector3 p2, float t2, Vector3 p3, float t3)
	{
		return default;
	}

	public static Vector3 CatmulRomInterpolate(float t, Vector3 p0, float t0, Vector3 p1, float t1, Vector3 p2, float t2, Vector3 p3, float t3)
	{
		return default;
	}

	public static Vector3 CatmulRomInterpolate(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
	{
		return default;
	}

	public static Vector3 CatmulRomInterpolate(float t, Waypoint w0, Waypoint w1, Waypoint w2, Waypoint w3)
	{
		return default;
	}

	public static void CatmulRomInterpolate(float t, List<Waypoint> nodes, ref Vector3 position, ref Vector3 tangent)
	{
	}

	public static void LinearInterpolate(float t, List<Waypoint> nodes, ref Vector3 position, ref Vector3 tangent)
	{
	}

	public static void CatmulRomSubdivide(List<Vector3> inPoints, int segmentSlices, List<Vector3> outPoints)
	{
	}

	public static bool RaySphereIntersect(Ray ray, Vector3 sphereCenter, float sphereRadius, ref float t)
	{
		return false;
	}

	public static bool RaySphereIntersect(Ray objectSpaceRay, float sphereRadius, ref float t)
	{
		return false;
	}

	public static bool CapsuleCapsuleOverlap(Vector3 x1, Vector3 x2, float xr, Vector3 y1, Vector3 y2, float yr)
	{
		return false;
	}

	public static bool SphereCapsuleOverlap(Vector3 sx, float sr, Vector3 cx1, Vector3 cx2, float cr)
	{
		return false;
	}

	public static bool SphereAABBOverlap(Vector3 c, float r, Bounds aabb)
	{
		return false;
	}

	public static int NearestPowerOf2(int x)
	{
		return 0;
	}

	public static int NextPowOfTwo(int n)
	{
		return 0;
	}
}
