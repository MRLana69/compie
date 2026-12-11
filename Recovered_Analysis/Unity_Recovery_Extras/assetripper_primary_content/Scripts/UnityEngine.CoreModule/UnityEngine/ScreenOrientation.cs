using System;

namespace UnityEngine;

public enum ScreenOrientation
{
	[Obsolete]
	Unknown = 0,
	Portrait = 1,
	PortraitUpsideDown = 2,
	LandscapeLeft = 3,
	LandscapeRight = 4,
	AutoRotation = 5,
	Landscape = LandscapeLeft
}
