using System;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class ReflectionProbe : Behaviour
{
	public enum ReflectionProbeEvent
	{
		ReflectionProbeAdded = 0,
		ReflectionProbeRemoved = 1
	}

	[CompilerGenerated]
	private static Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged;

	[CompilerGenerated]
	private static Action<Cubemap> defaultReflectionSet;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbeEvent probeEvent)
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void CallSetDefaultReflection(Cubemap defaultReflectionCubemap)
	{
	}
}
