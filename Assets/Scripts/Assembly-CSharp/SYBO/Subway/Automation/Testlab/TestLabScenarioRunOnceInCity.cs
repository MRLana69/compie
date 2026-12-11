using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioRunOnceInCity : TestLabAbstractScenario
	{
		[SerializeField]
		private string _scenarioKey;

		[SerializeField]
		private string _cityKey;

		[SerializeField]
		private int _runDuration;

		private int _hasRunFor;

		public override string Key => null;

		protected override Task OnExecute(CancellationToken ct)
		{
			return null;
		}

		private IEnumerator BeginHoverboardUsage()
		{
			return null;
		}
	}
}
