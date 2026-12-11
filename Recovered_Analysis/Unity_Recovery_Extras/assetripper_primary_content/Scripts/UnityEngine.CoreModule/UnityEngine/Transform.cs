using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine;

[UnityEngine.Scripting.RequiredByNativeCode]
public class Transform : Component, IEnumerable
{
	private class Enumerator : IEnumerator
	{
		private Transform outer;

		private int currentIndex;

		public object Current => null;

		internal Enumerator(Transform outer)
		{
		}

		public bool MoveNext()
		{
			return false;
		}

		public void Reset()
		{
		}
	}

	public Vector3 position
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localPosition
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 eulerAngles
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 localEulerAngles
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 right
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 up
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 forward
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Quaternion rotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Quaternion localRotation
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	internal RotationOrder rotationOrder
	{
		get
		{
			return RotationOrder.OrderXYZ;
		}
		set
		{
		}
	}

	public Vector3 localScale
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Transform parent
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	internal Transform parentInternal
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Matrix4x4 worldToLocalMatrix => default;

	public Matrix4x4 localToWorldMatrix => default;

	public Transform root => null;

	public int childCount
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return 0;
		}
	}

	public Vector3 lossyScale
	{
		[UnityEngine.Bindings.NativeMethod]
		get
		{
			return default;
		}
	}

	[UnityEngine.Bindings.NativeProperty]
	public bool hasChanged
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public int hierarchyCapacity
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int hierarchyCount => 0;

	protected Transform()
	{
	}

	internal Vector3 GetLocalEulerAngles(RotationOrder order)
	{
		return default;
	}

	internal void SetLocalEulerAngles(Vector3 euler, RotationOrder order)
	{
	}

	internal void SetLocalEulerHint(Vector3 euler)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	internal int GetRotationOrderInternal()
	{
		return 0;
	}

	[UnityEngine.Bindings.NativeMethod]
	internal void SetRotationOrderInternal(RotationOrder rotationOrder)
	{
	}

	private Transform GetParent()
	{
		return null;
	}

	public void SetParent(Transform p)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public void SetParent(Transform parent, bool worldPositionStays)
	{
	}

	public void SetPositionAndRotation(Vector3 position, Quaternion rotation)
	{
	}

	public void Translate(Vector3 translation, Space relativeTo)
	{
	}

	public void Translate(Vector3 translation)
	{
	}

	public void Translate(float x, float y, float z, Space relativeTo)
	{
	}

	public void Translate(float x, float y, float z)
	{
	}

	public void Translate(Vector3 translation, Transform relativeTo)
	{
	}

	public void Translate(float x, float y, float z, Transform relativeTo)
	{
	}

	public void Rotate(Vector3 eulers, Space relativeTo)
	{
	}

	public void Rotate(Vector3 eulers)
	{
	}

	public void Rotate(float xAngle, float yAngle, float zAngle, Space relativeTo)
	{
	}

	public void Rotate(float xAngle, float yAngle, float zAngle)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	internal void RotateAroundInternal(Vector3 axis, float angle)
	{
	}

	public void Rotate(Vector3 axis, float angle, Space relativeTo)
	{
	}

	public void Rotate(Vector3 axis, float angle)
	{
	}

	public void RotateAround(Vector3 point, Vector3 axis, float angle)
	{
	}

	public void LookAt(Transform target, Vector3 worldUp)
	{
	}

	public void LookAt(Transform target)
	{
	}

	public void LookAt(Vector3 worldPosition, Vector3 worldUp)
	{
	}

	public void LookAt(Vector3 worldPosition)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private void Internal_LookAt(Vector3 worldPosition, Vector3 worldUp)
	{
	}

	public Vector3 TransformDirection(Vector3 direction)
	{
		return default;
	}

	public Vector3 TransformDirection(float x, float y, float z)
	{
		return default;
	}

	public Vector3 InverseTransformDirection(Vector3 direction)
	{
		return default;
	}

	public Vector3 InverseTransformDirection(float x, float y, float z)
	{
		return default;
	}

	public Vector3 TransformVector(Vector3 vector)
	{
		return default;
	}

	public Vector3 TransformVector(float x, float y, float z)
	{
		return default;
	}

	public Vector3 InverseTransformVector(Vector3 vector)
	{
		return default;
	}

	public Vector3 InverseTransformVector(float x, float y, float z)
	{
		return default;
	}

	public Vector3 TransformPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 TransformPoint(float x, float y, float z)
	{
		return default;
	}

	public Vector3 InverseTransformPoint(Vector3 position)
	{
		return default;
	}

	public Vector3 InverseTransformPoint(float x, float y, float z)
	{
		return default;
	}

	private Transform GetRoot()
	{
		return null;
	}

	[UnityEngine.Bindings.FreeFunction]
	public void DetachChildren()
	{
	}

	public void SetAsFirstSibling()
	{
	}

	public void SetAsLastSibling()
	{
	}

	public void SetSiblingIndex(int index)
	{
	}

	[UnityEngine.Bindings.NativeMethod]
	internal void MoveAfterSibling(Transform transform, bool notifyEditorAndMarkDirty)
	{
	}

	public int GetSiblingIndex()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private static Transform FindRelativeTransformWithPath(Transform transform, string path, bool isActiveOnly)
	{
		return null;
	}

	public Transform Find(string n)
	{
		return null;
	}

	internal void SendTransformChangedScale()
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	public bool IsChildOf(Transform parent)
	{
		return false;
	}

	[Obsolete]
	public Transform FindChild(string n)
	{
		return null;
	}

	public IEnumerator GetEnumerator()
	{
		return null;
	}

	[Obsolete]
	public void RotateAround(Vector3 axis, float angle)
	{
	}

	[Obsolete]
	public void RotateAroundLocal(Vector3 axis, float angle)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	[UnityEngine.Bindings.NativeThrows]
	public Transform GetChild(int index)
	{
		return null;
	}

	[UnityEngine.Bindings.NativeMethod]
	[Obsolete]
	public int GetChildCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private int internal_getHierarchyCapacity()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	private void internal_setHierarchyCapacity(int value)
	{
	}

	[UnityEngine.Bindings.FreeFunction]
	private int internal_getHierarchyCount()
	{
		return 0;
	}

	[UnityEngine.Bindings.FreeFunction]
	internal bool IsNonUniformScaleTransform()
	{
		return false;
	}

	[SpecialName]
	private void get_position_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_position_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_localPosition_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localPosition_Injected(ref Vector3 value)
	{
	}

	private void GetLocalEulerAngles_Injected(RotationOrder order, out Vector3 ret)
	{
		ret = default;
	}

	private void SetLocalEulerAngles_Injected(ref Vector3 euler, RotationOrder order)
	{
	}

	private void SetLocalEulerHint_Injected(ref Vector3 euler)
	{
	}

	[SpecialName]
	private void get_rotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_rotation_Injected(ref Quaternion value)
	{
	}

	[SpecialName]
	private void get_localRotation_Injected(out Quaternion ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localRotation_Injected(ref Quaternion value)
	{
	}

	[SpecialName]
	private void get_localScale_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_localScale_Injected(ref Vector3 value)
	{
	}

	[SpecialName]
	private void get_worldToLocalMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_localToWorldMatrix_Injected(out Matrix4x4 ret)
	{
		ret = default;
	}

	private void SetPositionAndRotation_Injected(ref Vector3 position, ref Quaternion rotation)
	{
	}

	private void RotateAroundInternal_Injected(ref Vector3 axis, float angle)
	{
	}

	private void Internal_LookAt_Injected(ref Vector3 worldPosition, ref Vector3 worldUp)
	{
	}

	private void TransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
	{
		ret = default;
	}

	private void InverseTransformDirection_Injected(ref Vector3 direction, out Vector3 ret)
	{
		ret = default;
	}

	private void TransformVector_Injected(ref Vector3 vector, out Vector3 ret)
	{
		ret = default;
	}

	private void InverseTransformVector_Injected(ref Vector3 vector, out Vector3 ret)
	{
		ret = default;
	}

	private void TransformPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	private void InverseTransformPoint_Injected(ref Vector3 position, out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void get_lossyScale_Injected(out Vector3 ret)
	{
		ret = default;
	}

	private void RotateAround_Injected(ref Vector3 axis, float angle)
	{
	}

	private void RotateAroundLocal_Injected(ref Vector3 axis, float angle)
	{
	}
}
