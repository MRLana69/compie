using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioTravelToCity : TestLabAbstractScenario
	{
		[SerializeField]
		private string _scenarioKey;

		private const int MaxCities = 10;

		public override string Key => null;

		protected override Task OnExecute(CancellationToken ct)
		{
			return null;
		}
	}
}
