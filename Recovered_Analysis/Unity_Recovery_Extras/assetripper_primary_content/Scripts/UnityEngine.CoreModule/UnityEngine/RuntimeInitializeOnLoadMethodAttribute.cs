using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public class RuntimeInitializeOnLoadMethodAttribute : PreserveAttribute
{
	private RuntimeInitializeLoadType m_LoadType;

	private RuntimeInitializeLoadType loadType
	{
		set
		{
		}
	}

	public RuntimeInitializeOnLoadMethodAttribute()
	{
	}

	public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType loadType)
	{
	}
}
