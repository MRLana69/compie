using UnityEngine;

public static class JumpUtils
{
	public struct JumpCurve
	{
		public float Gravity;

		public float Height;

		public float EndOffsetY;

		public float ComputeDuration()
		{
			return 0f;
		}

		public void DrawGizmo(Vector3 initialPosition, float speed)
		{
		}
	}

	public static float FallingFromRestY(float t, float accelY)
	{
		return 0f;
	}

	public static float EvaluateJump(float y0, float y1, float accelY, float duration, float t)
	{
		return 0f;
	}

	public static float EvalulateInitialJumpVelocity(float y0, float y1, float accelY, float duration)
	{
		return 0f;
	}

	public static float RelativeJumpY(float t, float apexHeight, float accelY)
	{
		return 0f;
	}

	public static float JumpVelocityAt(float t, float apexHeight, float accelY)
	{
		return 0f;
	}

	public static float JumpApexTime(float apexHeight, float accelY)
	{
		return 0f;
	}

	public static float InitialJumpVelocity(float apexHeight, float accelY)
	{
		return 0f;
	}

	public static float JumpTime(float y0, float y1, float apexHeight, float accelY)
	{
		return 0f;
	}
}
