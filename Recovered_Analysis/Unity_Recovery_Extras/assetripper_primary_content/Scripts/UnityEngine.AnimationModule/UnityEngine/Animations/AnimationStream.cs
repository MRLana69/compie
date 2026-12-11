using System;
using UnityEngine.Scripting;

namespace UnityEngine.Animations;

[UnityEngine.Scripting.RequiredByNativeCode]
public struct AnimationStream
{
	private uint m_AnimatorBindingsVersion;

	private IntPtr constant;

	private IntPtr input;

	private IntPtr output;

	private IntPtr workspace;

	private IntPtr inputStreamAccessor;

	private IntPtr animationHandleBinder;
}
