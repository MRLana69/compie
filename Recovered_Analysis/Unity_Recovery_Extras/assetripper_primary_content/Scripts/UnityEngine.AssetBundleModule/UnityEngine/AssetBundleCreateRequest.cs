using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[UnityEngine.Scripting.RequiredByNativeCode]
public class AssetBundleCreateRequest : AsyncOperation
{
	public AssetBundle assetBundle
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return null;
		}
	}
}
