using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine.Android;

public class PermissionCallbacks : AndroidJavaProxy
{
	[CompilerGenerated]
	private Action<string> PermissionGranted;

	[CompilerGenerated]
	private Action<string> PermissionDenied;

	[CompilerGenerated]
	private Action<string> PermissionDeniedAndDontAskAgain;

	[Preserve]
	private void onPermissionGranted(string permissionName)
	{
	}

	[Preserve]
	private void onPermissionDenied(string permissionName)
	{
	}

	[Preserve]
	private void onPermissionDeniedAndDontAskAgain(string permissionName)
	{
	}
}
