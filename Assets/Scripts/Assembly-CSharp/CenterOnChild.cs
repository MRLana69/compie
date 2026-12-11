using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CenterOnChild : MonoBehaviour
{
	private UIScrollView mDrag;

	private GameObject _centeredObject;

	private GameObject _selectedObject;

	[NonSerialized]
	public bool characterWasClicked;

	[CompilerGenerated]
	private Action m_selectedObjectChanged;

	[CompilerGenerated]
	private Action m_selectedObjectReselected;

	public GameObject selectedObject
	{
		get
		{
			return null;
		}
		private set
		{
		}
	}

	public event Action selectedObjectChanged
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

	public event Action selectedObjectReselected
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

	public void ClearCenterObject()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDragFinished()
	{
	}

	private void OnSpringFinished()
	{
	}

	public void Recenter()
	{
	}

	public void CenterOnTransform(Transform target, bool instant = false)
	{
	}

	public bool CenterOnClosestChildAtPosition(Vector2 clickPositionOnScreen)
	{
		return false;
	}

	public void CharacterFocusedFromClick()
	{
	}
}
