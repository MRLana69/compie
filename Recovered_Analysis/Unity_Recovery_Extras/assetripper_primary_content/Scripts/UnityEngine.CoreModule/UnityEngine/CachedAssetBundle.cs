using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public struct CachedAssetBundle(string name, Hash128 hash)
{
	private string m_Name = null;

	private Hash128 m_Hash = default;

	public string name => null;

	public Hash128 hash => default;
}
