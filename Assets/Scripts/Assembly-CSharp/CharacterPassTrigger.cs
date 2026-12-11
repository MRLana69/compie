using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CharacterPassTrigger : TrackEventTrigger
{
	private Transform _transform;

	private BoxCollider _collider;

	[CompilerGenerated]
	private EventHandler m_Triggered;

	public float EndPosition => 0f;

	public event EventHandler Triggered
	{
		[CompilerGenerated]
		add
		{
		}
		[CompilerGenerated]
		remove
		{
		}
	}

	private void Awake()
	{
	}

	private void OnTriggerEnter(Collider other)
	{
	}

	protected void OnDrawGizmosSelected()
	{
	}
}
