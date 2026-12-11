using System.Threading.Tasks;

namespace SYBO.Subway.App
{
	internal abstract class AttDialogAbstractImplementation
	{
		private const string ATTKey = "att_tracking";

		private const string ATTSamplingKey = "att_sampling";

		private const string ATTAgeKey = "att_age";

		public abstract Task Show();

		public abstract bool NeedsToBeShown();
	}
}
