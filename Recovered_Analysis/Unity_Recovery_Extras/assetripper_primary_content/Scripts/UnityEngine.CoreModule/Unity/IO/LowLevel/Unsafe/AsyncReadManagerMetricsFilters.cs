using System.Runtime.InteropServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace Unity.IO.LowLevel.Unsafe;

[StructLayout((LayoutKind)0)]
[UnityEngine.Bindings.NativeAsStruct]
[UnityEngine.Scripting.RequiredByNativeCode]
public class AsyncReadManagerMetricsFilters
{
	internal ulong[] TypeIDs;

	internal ProcessingState[] States;

	internal FileReadType[] ReadTypes;

	internal Priority[] PriorityLevels;

	internal AssetLoadingSubsystem[] Subsystems;
}
