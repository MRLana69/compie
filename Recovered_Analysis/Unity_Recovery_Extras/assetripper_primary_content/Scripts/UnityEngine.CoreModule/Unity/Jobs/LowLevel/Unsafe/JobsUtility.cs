using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.Jobs.LowLevel.Unsafe;

[UnityEngine.Bindings.NativeType]
public static class JobsUtility
{
	public struct JobScheduleParameters
	{
		public JobHandle Dependency;

		public int ScheduleMode;

		public IntPtr ReflectionData;

		public IntPtr JobDataPtr;
	}

	internal delegate void PanicFunction_();

	internal static PanicFunction_ PanicFunction;

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static void InvokePanicFunction()
	{
	}
}
