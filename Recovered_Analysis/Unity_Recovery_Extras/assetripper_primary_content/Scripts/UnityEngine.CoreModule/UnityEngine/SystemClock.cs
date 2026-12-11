using System;
using UnityEngine.Bindings;

namespace UnityEngine;

[UnityEngine.Bindings.VisibleToOtherModules]
internal class SystemClock
{
	private static readonly DateTime s_Epoch;

	public static DateTime now => default;
}
