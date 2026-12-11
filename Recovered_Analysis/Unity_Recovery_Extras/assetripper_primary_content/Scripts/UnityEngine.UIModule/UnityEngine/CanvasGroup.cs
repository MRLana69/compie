using UnityEngine.Bindings;

namespace UnityEngine;

public sealed class CanvasGroup : Behaviour, ICanvasRaycastFilter
{
	[UnityEngine.Bindings.NativeProperty]
	public float alpha
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool interactable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool blocksRaycasts
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool ignoreParentGroups
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsRaycastLocationValid(Vector2 sp, Camera eventCamera)
	{
		return false;
	}
}
