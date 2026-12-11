using System;
using System.Collections.Generic;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public class AnimatorOverrideController : RuntimeAnimatorController
{
	internal delegate void OnOverrideControllerDirtyCallback();

	internal OnOverrideControllerDirtyCallback OnOverrideControllerDirty;

	public RuntimeAnimatorController runtimeAnimatorController
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return null;
		}
		[UnityEngine.Bindings.NativeMethod]
		set
		{
		}
	}

	// C# has no syntax for parameterized property 'Item'.
	public AnimationClip get_Item(string name)
	{
		return null;
	}

	public void set_Item(string name, AnimationClip value)
	{
	}

	// C# has no syntax for parameterized property 'Item'.
	public AnimationClip get_Item(AnimationClip clip)
	{
		return null;
	}

	public void set_Item(AnimationClip clip, AnimationClip value)
	{
	}

	public int overridesCount
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	[Obsolete]
	public AnimationClipPair[] clips
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public AnimatorOverrideController()
	{
	}

	public AnimatorOverrideController(RuntimeAnimatorController controller)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_Create([UnityEngine.Writable] AnimatorOverrideController self, RuntimeAnimatorController controller)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	private AnimationClip Internal_GetClipByName(string name, bool returnEffectiveClip)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	private void Internal_SetClipByName(string name, AnimationClip clip)
	{
	}

	private AnimationClip GetClip(AnimationClip originalClip, bool returnEffectiveClip)
	{
		return null;
	}

	private void SetClip(AnimationClip originalClip, AnimationClip overrideClip, bool notify)
	{
	}

	private void SendNotification()
	{
	}

	private AnimationClip GetOriginalClip(int index)
	{
		return null;
	}

	private AnimationClip GetOverrideClip(AnimationClip originalClip)
	{
		return null;
	}

	public void GetOverrides(List<KeyValuePair<AnimationClip, AnimationClip>> overrides)
	{
	}

	public void ApplyOverrides(IList<KeyValuePair<AnimationClip, AnimationClip>> overrides)
	{
	}

	internal void PerformOverrideClipListCleanup()
	{
	}

	[UnityEngine.Scripting.RequiredByNativeCode]
	internal static void OnInvalidateOverrideController(AnimatorOverrideController controller)
	{
	}
}
