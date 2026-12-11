using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine;

[StructLayout((LayoutKind)0)]
public sealed class LightProbes : Object
{
	[CompilerGenerated]
	private static Action tetrahedralizationCompleted;

	[CompilerGenerated]
	private static Action needsRetetrahedralization;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void Internal_CallTetrahedralizationCompletedFunction()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void Internal_CallNeedsRetetrahedralizationFunction()
	{
	}
}
