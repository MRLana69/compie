using System;
using System.Runtime.CompilerServices;
using SYBO.Components.Utilities;
using UnityEngine;

namespace SYBO.Subway.Inputs
{
	public class InputManager : SingletonMonoBehaviour<InputManager>
	{
		[SerializeField]
		private Game.SwipeInfo _swipeInfo;

		private bool _isEnabled;

		private InputEventArgs _previousInputEventArgs;

		private InputEventArgs _currentInputEventArgs;

		private Swipe _currentSwipe;

		private float _lastTapTime;

		private Camera __gameCamera;

		private Camera __menuCamera;

		private int _lastInputFrame;

		[CompilerGenerated]
		private EventHandler<InputEventArgs> m_OnInputEvent;

		public bool IsEnabled
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public InputEventArgs PreviousInputEventArgs => null;

		public InputEventArgs CurrentInputEventArgs => null;

		public bool WasButtonClicked { get; set; }

		private Camera _gameCamera => null;

		private Camera _menuCamera => null;

		public event EventHandler<InputEventArgs> OnInputEvent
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

		protected void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		protected void Update()
		{
		}

		private void ProcessKeyCode(KeyCode keyCode)
		{
		}

		private void HandleControls()
		{
		}

		private void HandleDebugControls()
		{
		}

		private SwipeDir AnalyzeSwipe(Swipe nextSwipe)
		{
			return SwipeDir.Up;
		}

		private bool HandleTap()
		{
			return false;
		}

		private void ConvertSwipeToInputEventAndRaise(Swipe swipe, SwipeDir swipeDir)
		{
		}

		protected override void SubclassInitialize()
		{
		}

		public void SendInputEvent(InputEventArgs inputEventArgs)
		{
		}

		private void RaiseOnInputEvent(InputEventArgs inputEventArgs)
		{
		}
	}
}
