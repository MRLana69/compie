using System.Threading;
using System.Threading.Tasks;

namespace SYBO.Subway.Automation.Testlab
{
	public class TestLabScenarioTryAllBoards : TestLabAbstractScenario
	{
		public override string Key => null;

		protected override Task OnExecute(CancellationToken ct)
		{
			return null;
		}
	}
}
