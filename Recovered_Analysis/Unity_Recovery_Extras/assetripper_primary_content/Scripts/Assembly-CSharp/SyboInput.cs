using System;
using System.Runtime.CompilerServices;
using SYBO.Components.Utilities;
using UnityEngine;

public class SyboInput : SingletonMonoBehaviour<SyboInput>
{
	public delegate void SendTapDelegate();

	public delegate void SendDoubleTapDelegate();

	[Serializable]
	public class InputInfo
	{
		public float distanceMin;

		public float doubleTapDuration;
	}

	public class Swipe
	{
		public Vector3 start;

		public Vector3 end;

		public float startTime;

		public float endTime;
	}

	public Action<GestureInputType> OnGestureInput;

	public Action OnExclusiveInputChanged;

	[CompilerGenerated]
	private SendTapDelegate m_OnDelayedSingleTap;

	[CompilerGenerated]
	private SendDoubleTapDelegate m_OnDoubleTap;

	[CompilerGenerated]
	private SendTapDelegate m_OnSingleTap;

	[SerializeField]
	private InputInfo _swipeInfo;

	private GestureInputType? _exclusiveInput;

	private Camera _camera;

	private Swipe _currentSwipe;

	private float _lastTapTime;

	private bool _wasDoubleTapped;

	private bool _isTouchOverUI;

	public GestureInputType? ExclusiveInput
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public event SendTapDelegate OnDelayedSingleTap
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

	public event SendDoubleTapDelegate OnDoubleTap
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

	public event SendTapDelegate OnSingleTap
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

	private void HandleControls()
	{
	}

	private void CheckSwipeDir(GestureInputType swipeDir)
	{
	}

	private GestureInputType AnalyzeSwipe(Swipe swipe)
	{
		return GestureInputType.None;
	}

	private void HandleTap()
	{
	}

	private bool CheckInput(GestureInputType input)
	{
		return false;
	}

	private void Update()
	{
	}
}
