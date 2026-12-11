using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public sealed class AvatarMask : Object
{
	[Obsolete]
	public int humanoidBodyPartCount => 0;

	public int transformCount
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	internal bool hasFeetIK => false;

	[UnityEngine.Bindings.FreeFunction]
	private static void Internal_Create([UnityEngine.Writable] AvatarMask self)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	public bool GetHumanoidBodyPartActive(AvatarMaskBodyPart index)
	{
		return false;
	}

	[UnityEngine.Bindings.NativeMethod]
	public void SetHumanoidBodyPartActive(AvatarMaskBodyPart index, bool value)
	{
	}

	public void AddTransformPath(Transform transform)
	{
	}

	public void AddTransformPath(Transform transform, bool recursive)
	{
	}

	public void RemoveTransformPath(Transform transform)
	{
	}

	public void RemoveTransformPath(Transform transform, bool recursive)
	{
	}

	public string GetTransformPath(int index)
	{
		return null;
	}

	public void SetTransformPath(int index, string path)
	{
	}

	private float GetTransformWeight(int index)
	{
		return 0f;
	}

	private void SetTransformWeight(int index, float weight)
	{
	}

	public bool GetTransformActive(int index)
	{
		return false;
	}

	public void SetTransformActive(int index, bool value)
	{
	}

	internal void Copy(AvatarMask other)
	{
	}
}
