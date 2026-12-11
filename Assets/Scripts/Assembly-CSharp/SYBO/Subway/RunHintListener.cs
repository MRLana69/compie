using System;
using System.Runtime.CompilerServices;

namespace SYBO.Subway
{
	public abstract class RunHintListener
	{
		private enum State
		{
			None = 0,
			ReadyToShow = 1,
			Hidden = 2
		}

		private State _currentState;

		private RunHint _hint;

		[CompilerGenerated]
		private Action<bool> m_OnHintStateChanged;

		public RunHint Hint => null;

		public event Action<bool> OnHintStateChanged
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

		public abstract void StartListening();

		public abstract void StopListening();

		public abstract bool GetCurrentState();

		public void Initialize(RunHint hint)
		{
		}

		protected void OnConditionChanged(bool active)
		{
		}

		private void HideHint()
		{
		}
	}
}
