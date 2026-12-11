using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.UsedByNativeCode]
public class Avatar : Object
{
	public bool isValid
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public bool isHuman
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return false;
		}
	}

	public HumanDescription humanDescription => default;

	private Avatar()
	{
	}

	internal void SetMuscleMinMax(int muscleId, float min, float max)
	{
	}

	internal void SetParameter(int parameterId, float value)
	{
	}

	internal float GetAxisLength(int humanId)
	{
		return 0f;
	}

	internal Quaternion GetPreRotation(int humanId)
	{
		return default;
	}

	internal Quaternion GetPostRotation(int humanId)
	{
		return default;
	}

	internal Quaternion GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q)
	{
		return default;
	}

	internal Quaternion GetZYRoll(int humanId, Vector3 uvw)
	{
		return default;
	}

	internal Vector3 GetLimitSign(int humanId)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal float Internal_GetAxisLength(int humanId)
	{
		return 0f;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal Quaternion Internal_GetPreRotation(int humanId)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal Quaternion Internal_GetPostRotation(int humanId)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal Quaternion Internal_GetZYPostQ(int humanId, Quaternion parentQ, Quaternion q)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal Quaternion Internal_GetZYRoll(int humanId, Vector3 uvw)
	{
		return default;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal Vector3 Internal_GetLimitSign(int humanId)
	{
		return default;
	}

	[SpecialName]
	private void get_humanDescription_Injected(out HumanDescription ret)
	{
		ret = default;
	}

	private void Internal_GetPreRotation_Injected(int humanId, out Quaternion ret)
	{
		ret = default;
	}

	private void Internal_GetPostRotation_Injected(int humanId, out Quaternion ret)
	{
		ret = default;
	}

	private void Internal_GetZYPostQ_Injected(int humanId, ref Quaternion parentQ, ref Quaternion q, out Quaternion ret)
	{
		ret = default;
	}

	private void Internal_GetZYRoll_Injected(int humanId, ref Vector3 uvw, out Quaternion ret)
	{
		ret = default;
	}

	private void Internal_GetLimitSign_Injected(int humanId, out Vector3 ret)
	{
		ret = default;
	}
}
