using System;
using System.Runtime.InteropServices;

namespace UnityEngine;

[Serializable]
[StructLayout((LayoutKind)0)]
[Obsolete]
public class AnimationClipPair
{
	public AnimationClip originalClip;

	public AnimationClip overrideClip;
}
