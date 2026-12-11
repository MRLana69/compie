using System;
using System.Runtime.CompilerServices;

namespace Info
{
	public static class ScoreMultiplierInfo
	{
		[CompilerGenerated]
		private static Action m_onScoreMultiplierChanged;

		public static int scoreMultiplier => 0;

		public static int rawMultiplier => 0;

		public static event Action onScoreMultiplierChanged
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

		public static void TriggerOnScoreMultiplierChanged()
		{
		}
	}
}
