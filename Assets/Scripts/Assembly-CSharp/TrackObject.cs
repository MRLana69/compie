using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TrackObject : MonoBehaviour
{
	[SerializeField]
	private bool _debugActivateOnStart;

	private bool _initialized;

	private Transform _transform;

	private bool _active;

	private TrackObject[] _childTrackObjects;

	private bool _propagateActivationStateToChildren;

	[CompilerGenerated]
	private Action m_OnActivate;

	[CompilerGenerated]
	private Action m_OnDeactivate;

	public Transform Transform => null;

	public bool Active => false;

	public bool PropagateActivationStateToChildren
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public event Action OnActivate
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

	public event Action OnDeactivate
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

	public void Hack_PropagateActivationStateToChildrenImmediately()
	{
	}

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void InitializeCheck()
	{
	}

	private void ActivateChildren()
	{
	}

	private void DeactivateChildren()
	{
	}

	public void Activate()
	{
	}

	public void Deactivate()
	{
	}
}
