using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
[ExcludeFromDocs]
public class RemoteConfigSettings
{
	[NonSerialized]
	internal IntPtr m_Ptr;

	[CompilerGenerated]
	private Action<bool> Updated;

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void RemoteConfigSettingsUpdated(RemoteConfigSettings rcs, bool wasLastUpdatedFromServer)
	{
	}
}
