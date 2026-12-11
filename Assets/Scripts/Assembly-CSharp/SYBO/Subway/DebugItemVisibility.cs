using System;

namespace SYBO.Subway
{
	[Flags]
	public enum DebugItemVisibility
	{
		Editor = 1,
		Enterprise = 2,
		AdHoc = 4,
		Compat = 8,
		PerfTest = 0x10,
		Store = 0x20
	}
}
