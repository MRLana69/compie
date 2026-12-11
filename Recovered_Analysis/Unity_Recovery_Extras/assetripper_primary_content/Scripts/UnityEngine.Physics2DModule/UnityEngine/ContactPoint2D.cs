using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct ContactPoint2D
{
	private Vector2 m_Point;

	private Vector2 m_Normal;

	private Vector2 m_RelativeVelocity;

	private float m_Separation;

	private float m_NormalImpulse;

	private float m_TangentImpulse;

	private int m_Collider;

	private int m_OtherCollider;

	private int m_Rigidbody;

	private int m_OtherRigidbody;

	private int m_Enabled;
}
