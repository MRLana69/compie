using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct Keyframe
{
	private float m_Time = 0f;

	private float m_Value = 0f;

	private float m_InTangent = 0f;

	private float m_OutTangent = 0f;

	private int m_WeightedMode = 0;

	private float m_InWeight = 0f;

	private float m_OutWeight = 0f;

	public float time => 0f;

	public Keyframe(float time, float value)
	{
	}

	public Keyframe(float time, float value, float inTangent, float outTangent)
	{
	}
}
