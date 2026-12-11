using System;

namespace UnityEngine;

public enum RuntimePlatform
{
	OSXEditor = 0,
	OSXPlayer = 1,
	WindowsPlayer = 2,
	[Obsolete]
	OSXWebPlayer = 3,
	[Obsolete]
	OSXDashboardPlayer = 4,
	[Obsolete]
	WindowsWebPlayer = 5,
	WindowsEditor = 7,
	IPhonePlayer = 8,
	[Obsolete]
	XBOX360 = 10,
	[Obsolete]
	PS3 = 9,
	Android = 11,
	[Obsolete]
	NaCl = 12,
	[Obsolete]
	FlashPlayer = 15,
	LinuxPlayer = 13,
	LinuxEditor = 16,
	WebGLPlayer = 17,
	[Obsolete]
	MetroPlayerX86 = 18,
	WSAPlayerX86 = MetroPlayerX86,
	[Obsolete]
	MetroPlayerX64 = 19,
	WSAPlayerX64 = MetroPlayerX64,
	[Obsolete]
	MetroPlayerARM = 20,
	WSAPlayerARM = MetroPlayerARM,
	[Obsolete]
	WP8Player = 21,
	[Obsolete]
	BlackBerryPlayer = 22,
	[Obsolete]
	TizenPlayer = 23,
	[Obsolete]
	PSP2 = 24,
	PS4 = 25,
	[Obsolete]
	PSM = 26,
	XboxOne = 27,
	[Obsolete]
	SamsungTVPlayer = 28,
	[Obsolete]
	WiiU = 30,
	tvOS = 31,
	Switch = 32,
	Lumin = 33,
	Stadia = 34,
	CloudRendering = 35,
	[Obsolete]
	GameCoreScarlett = 36,
	GameCoreXboxSeries = GameCoreScarlett,
	GameCoreXboxOne = 37,
	PS5 = 38
}
