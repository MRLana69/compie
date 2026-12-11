using SYBO.Common.Automation;
using SYBO.Common.Automation.Steps;

namespace SYBO.Subway.Benchmarking
{
	public class SubwayMemoryBenchmark : SubwayBenchmark
	{
		private const int CycleCount = 3;

		private const int UIRepeatCount = 10;

		private const float DurationSeconds = 180f;

		private const float SampleInterval = 6f;

		private static string[] _popups;

		private static string[] _screens;

		private bool _forceAllCharacters;

		private bool _forceAllBoards;

		public override bool RequiresConfirmation => false;

		public override string ConfirmationMessage => null;

		public SubwayMemoryBenchmark(bool forceAllCharacters, bool forceAllBoards)
			: base(null, null, null)
		{
		}

		public override void Initialize()
		{
		}

		private static void CachePopupsAndScreens()
		{
		}

		private static IAutomationStep[] GenerateCompleteMemoryTestSteps(int totalRepeatCount, int uiRepeatCount)
		{
			return null;
		}

		private static IAutomationStep GenerateUICompoundSteps(int count)
		{
			return null;
		}

		private static CompoundAutomationStep GenerateSingleUICompoundStep()
		{
			return null;
		}
	}
}
