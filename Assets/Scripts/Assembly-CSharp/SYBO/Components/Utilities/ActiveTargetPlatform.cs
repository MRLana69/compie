using System;

namespace SYBO.Components.Utilities
{
	[Flags]
	public enum ActiveTargetPlatform
	{
		Unknown = 0,
		Android = 1,
		iOS = 2,
		Standalone = Android | iOS
	}
}
