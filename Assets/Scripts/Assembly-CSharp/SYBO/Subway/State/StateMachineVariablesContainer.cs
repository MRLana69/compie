using SYBO.Common;
using SYBO.Subway.Analytics;
using SYBO.Subway.Meta;
using UnityEngine;

namespace SYBO.Subway.State
{
	public class StateMachineVariablesContainer : MonoBehaviour
	{
		public IntVariable PauseCountdown;

		public BoolVariable RunPaused;

		public BoolVariable CountdownActive;

		public BoolVariable IsInPlayState;

		public ActivePowerups ActivePowerups;

		public JetpackCoinSpawner JetpackCoinSpawner;

		public AnalyticsHelper AnalyticsHelper;

		public MissionTargetHelper MissionTargetHelper;
	}
}
