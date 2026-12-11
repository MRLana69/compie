using System.Runtime.CompilerServices;

namespace UnityEngine;

public class CharacterController : Collider
{
	public float radius => 0f;

	public float height
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 center
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float skinWidth => 0f;

	public bool detectCollisions
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public CollisionFlags Move(Vector3 motion)
	{
		return CollisionFlags.None;
	}

	private CollisionFlags Move_Injected(ref Vector3 motion)
	{
		return CollisionFlags.None;
	}

	[SpecialName]
	private void get_center_Injected(out Vector3 ret)
	{
		ret = default;
	}

	[SpecialName]
	private void set_center_Injected(ref Vector3 value)
	{
	}
}
