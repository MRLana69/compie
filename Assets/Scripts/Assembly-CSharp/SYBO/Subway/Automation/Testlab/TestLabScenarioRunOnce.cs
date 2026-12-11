using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioRunOnce : TestLabAbstractScenario
	{
		[SerializeField]
		private int _runDuration;

		[SerializeField]
		private string _scenarioKey;

		[SerializeField]
		private bool _disable3DRendering;

		public override string Key => null;

		protected override Task OnExecute(CancellationToken ct)
		{
			return null;
		}
	}
}
