using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine.U2D;

[Serializable]
[UnityEngine.Bindings.NativeType]
[UnityEngine.Scripting.RequiredByNativeCode]
public struct SpriteBone
{
	[SerializeField]
	private string m_Name;

	[SerializeField]
	private Vector3 m_Position;

	[SerializeField]
	private Quaternion m_Rotation;

	[SerializeField]
	private float m_Length;

	[SerializeField]
	private int m_ParentId;
}
