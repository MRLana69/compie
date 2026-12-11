using UnityEngine.Scripting;

namespace UnityEngine;

internal class ScriptingUtility
{
	private struct TestClass
	{
		public int value;
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	private static bool IsManagedCodeWorking()
	{
		return false;
	}
}
