using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public class DefaultExecutionOrder : Attribute
{
	private int m_Order;

	public int order => 0;
}
