using System;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public sealed class HelpURLAttribute : Attribute
{
	internal readonly string m_Url;

	internal readonly bool m_Dispatcher;

	internal readonly string m_DispatchingFieldName;

	public HelpURLAttribute(string url)
	{
	}
}
