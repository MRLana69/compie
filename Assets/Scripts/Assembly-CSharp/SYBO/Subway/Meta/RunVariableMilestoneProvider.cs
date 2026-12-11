using System;
using System.Runtime.CompilerServices;

namespace SYBO.Subway.Meta
{
	public class RunVariableMilestoneProvider : MilestoneProvider
	{
		[CompilerGenerated]
		private Action<bool> m_OnToggle;

		private RunSessionVariable _runSessionVariable;

		public event Action<bool> OnToggle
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

		public RunVariableMilestoneProvider(RunVariableGroup runVariableGroup, bool onBoard, bool onRunning, Milestone data)
			: base(null)
		{
		}

		public override long GetCurrent()
		{
			return 0L;
		}

		public void Initialize()
		{
		}

		private int GetPointsEarned()
		{
			return 0;
		}

		public override void StartListening()
		{
		}

		public override void StopListening()
		{
		}

		private void Toggle(bool active)
		{
		}

		public bool ShouldShowScore()
		{
			return false;
		}
	}
}
