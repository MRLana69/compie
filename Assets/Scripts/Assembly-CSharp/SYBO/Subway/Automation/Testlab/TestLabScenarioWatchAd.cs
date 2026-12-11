using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioWatchAd : TestLabAbstractScenario
	{
		private const int RunTimeInMillis = 10000;

		[SerializeField]
		private int _adWatchCount;

		[SerializeField]
		private string _scenarioKey;

		public override string Key => null;

		protected override Task OnExecute(CancellationToken ct)
		{
			return null;
		}
	}
}
