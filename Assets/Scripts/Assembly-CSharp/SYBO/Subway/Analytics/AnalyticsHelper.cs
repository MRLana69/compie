using SYBO.Common;
using UnityEngine;

namespace SYBO.Subway.Analytics
{
	[EasyScriptableObject]
	public class AnalyticsHelper : ScriptableObject
	{
		public RunStats Stats;

		public static AnalyticsHelper Instance;

		public bool HasSentRunFinishedEvent { get; set; }

		private void OnEnable()
		{
		}

		public void StartNewGame()
		{
		}

		public void HandleHoverboardUsed()
		{
		}

		public void HandleHoverboardHit()
		{
		}

		public void HandleHeadstartUsed()
		{
		}

		public void HandleScoreBoosterUsed()
		{
		}

		public void HandleTokenCollected()
		{
		}

		public void HandleKeyCollected()
		{
		}

		public void HandleCoinsCollected(int coins)
		{
		}

		public void HandleBoxCollected()
		{
		}

		public void HandleLetterCollected()
		{
		}

		public void HandleStumble()
		{
		}

		public void HandlePointsChanged()
		{
		}

		public void HandleRevive(ReviveChoiceType type)
		{
		}

		public void UpdateRunEndStats()
		{
		}

		public void Reset()
		{
		}

		private string SetChallengesSetMapping()
		{
			return null;
		}
	}
}
