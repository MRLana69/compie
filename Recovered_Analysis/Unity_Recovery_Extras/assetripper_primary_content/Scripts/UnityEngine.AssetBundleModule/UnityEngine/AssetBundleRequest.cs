using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public class AssetBundleRequest : ResourceRequest
{
	public new Object asset => null;

	public Object[] allAssets
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return null;
		}
	}

	[UnityEngine.Bindings.NativeMethod]
	protected override Object GetResult()
	{
		return null;
	}
}
