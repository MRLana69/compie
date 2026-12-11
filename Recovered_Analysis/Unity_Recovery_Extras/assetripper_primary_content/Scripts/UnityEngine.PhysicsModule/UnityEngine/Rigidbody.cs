using System.Runtime.CompilerServices;

namespace UnityEngine;

public class Rigidbody : Component
{
	public Vector3 position => default;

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

	public void MovePosition(Vector3 position)
	{
	}

	public void MoveRotation(Quaternion rot)
	{
	}

	[SpecialName]
	private void get_position_Injected(out Vector3 ret)
	{
		ret = default;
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

	private void MovePosition_Injected(ref Vector3 position)
	{
	}

	private void MoveRotation_Injected(ref Quaternion rot)
	{
	}
}
