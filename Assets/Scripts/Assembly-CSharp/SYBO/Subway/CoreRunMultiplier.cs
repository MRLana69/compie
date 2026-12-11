using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace SYBO.Subway
{
	public class CoreRunMultiplier
	{
		private int _boosterMultiplier;

		private int _mysteryPowerupMultiplier;

		private bool _doubleScorePowerupActive;

		private List<int> _boosterTierMultiplier;

		[CompilerGenerated]
		private Action<int> m_OnScoreBoosterMultiplierApplied;

		[CompilerGenerated]
		private Action<int> m_OnMysteryPowerupMultiplierApplied;

		[CompilerGenerated]
		private Action<bool> m_OnDoubleScorePowerupMultiplierApplied;

		[CompilerGenerated]
		private Action m_OnReset;

		public int TotalValue => 0;

		public int MysteryPowerupMultiplier
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		public bool DoubleScorePowerupActive
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public event Action<int> OnScoreBoosterMultiplierApplied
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

		public event Action<int> OnMysteryPowerupMultiplierApplied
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

		public event Action<bool> OnDoubleScorePowerupMultiplierApplied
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

		public event Action OnReset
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

		public void AssignScoreBoosterMultipliers(List<int> boosterTierMultipliers)
		{
		}

		public void Reset()
		{
		}

		public void UpdateScoreBoosterTier(int newTier)
		{
		}
	}
}
