using System;
using UnityEngine;

[Serializable]
public class SmoothDampVector3
{
	[SerializeField]
	private Vector3 _target;

	[SerializeField]
	private float _smoothTime;

	private Vector3 _value;

	private Vector3 _velocity;

	public Vector3 Target
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float SmoothTime
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public Vector3 Value
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public Vector3 Velocity
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public SmoothDampVector3(Vector3 value, float smoothTime)
	{
	}

	public void Update()
	{
	}

	public override string ToString()
	{
		return null;
	}
}
