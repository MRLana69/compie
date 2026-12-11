using System;

namespace UnityEngine;

public enum AnimationCullingType
{
	AlwaysAnimate = 0,
	BasedOnRenderers = 1,
	[Obsolete]
	BasedOnClipBounds = 2,
	[Obsolete]
	BasedOnUserBounds = 3
}
