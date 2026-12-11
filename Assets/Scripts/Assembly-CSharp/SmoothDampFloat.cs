using System;
using UnityEngine;

[Serializable]
public class SmoothDampFloat
{
	[SerializeField]
	private float _target;

	[SerializeField]
	private float _smoothTime;

	private float _value;

	[HideInInspector]
	public float valueSpeed;

	public float Target
	{
		get
		{
			return 0f;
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

	public float Value
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public SmoothDampFloat(float value, float smoothTime)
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
