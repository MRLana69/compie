using System.Threading;
using System.Threading.Tasks;
using UnityEngine;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioCrossPromoVideo : TestLabAbstractScenario
	{
		[SerializeField]
		private string _scenarioKey;

		public override string Key => null;

		protected override Task OnExecute(CancellationToken ct)
		{
			return null;
		}
	}
}
