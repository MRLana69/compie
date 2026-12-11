using SYBO.Common;
using SYBO.Subway.Meta;

namespace SYBO.Subway.State
{
	public class RunStateInitialize : BaseStateMachineState
	{
		private EventChannel _initializationFinishedEvent;

		private ThemeSystem _themeSystem;

		private RouteGenerationSystem _routeGenerationSystem;

		private MainCharacterSystem _mainCharacterSystem;

		private HoverboardSystem _hoverboardSystem;

		private AchievementSystem _achievementSystem;

		private TrainAudioSystem _trainAudioSystem;

		private const int TotalWorkingSystems = 3;

		private int _workingSystems;

		protected override void SetupVariables()
		{
		}

		protected override void OnInitSystems()
		{
		}

		protected override void OnEnterState()
		{
		}

		protected override void OnStateUpdate()
		{
		}

		public override void ExitState()
		{
		}

		private void OnThemeLoadSuccess(ThemeConfig config)
		{
		}

		private void OnCharacterLoadDone(bool success)
		{
		}

		private void OnBoardLoaded()
		{
		}
	}
}
