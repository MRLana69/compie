using System;
using UnityEngine.Scripting;

namespace UnityEngine.Serialization;

[UnityEngine.Scripting.RequiredByNativeCode]
public class FormerlySerializedAsAttribute : Attribute
{
	private string m_oldName;

	public FormerlySerializedAsAttribute(string oldName)
	{
	}
}
