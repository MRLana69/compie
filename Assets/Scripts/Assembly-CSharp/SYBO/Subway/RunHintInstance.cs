using System;
using System.Runtime.CompilerServices;

namespace SYBO.Subway
{
	public class RunHintInstance
	{
		private enum State
		{
			None = 0,
			ReadyToShow = 1,
			Showing = 2,
			Hidden = 3
		}

		public RunHintListener HintListener;

		public RunHintsController.HintVisuals Visuals;

		[CompilerGenerated]
		private Action<RunHintInstance> m_OnShowHint;

		[CompilerGenerated]
		private Action<RunHintInstance, bool> m_OnHintAvailabilityChanged;

		[CompilerGenerated]
		private Action<RunHintInstance> m_OnHideHint;

		private State _currentState;

		private float _timer;

		public bool IsAvailable { get; set; }

		public event Action<RunHintInstance> OnShowHint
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

		public event Action<RunHintInstance, bool> OnHintAvailabilityChanged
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

		public event Action<RunHintInstance> OnHideHint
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

		public void Initialize()
		{
		}

		public void Cleanup()
		{
		}

		public void Update(float deltaTime)
		{
		}

		public void SetReadyToShow()
		{
		}

		public void SetShowing()
		{
		}

		public void SetAsHidden()
		{
		}

		private bool ShouldShow()
		{
			return false;
		}

		private bool ShouldHide()
		{
			return false;
		}

		private void OnHintStateChanged(bool available)
		{
		}
	}
}
