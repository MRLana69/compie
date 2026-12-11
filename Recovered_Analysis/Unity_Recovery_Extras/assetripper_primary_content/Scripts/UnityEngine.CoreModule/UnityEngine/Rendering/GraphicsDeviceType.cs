using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering;

[UnityEngine.Scripting.UsedByNativeCode]
public enum GraphicsDeviceType
{
	[Obsolete]
	OpenGL2 = 0,
	[Obsolete]
	Direct3D9 = 1,
	Direct3D11 = 2,
	[Obsolete]
	PlayStation3 = 3,
	Null = 4,
	[Obsolete]
	Xbox360 = 6,
	OpenGLES2 = 8,
	OpenGLES3 = 11,
	[Obsolete]
	PlayStationVita = 12,
	PlayStation4 = 13,
	XboxOne = 14,
	[Obsolete]
	PlayStationMobile = 15,
	Metal = 16,
	OpenGLCore = 17,
	Direct3D12 = 18,
	[Obsolete]
	N3DS = 19,
	Vulkan = 21,
	Switch = 22,
	XboxOneD3D12 = 23,
	GameCoreXboxOne = 24,
	[Obsolete]
	GameCoreScarlett = 25,
	GameCoreXboxSeries = GameCoreScarlett,
	PlayStation5 = 26,
	PlayStation5NGGC = 27
}
