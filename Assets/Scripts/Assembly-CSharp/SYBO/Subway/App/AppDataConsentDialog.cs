using System.Threading.Tasks;
using SYBO.Components.UI;

namespace SYBO.Subway.App
{
	public class AppDataConsentDialog
	{
		public const string ATTPlayerPref = "ATTShownPrompt";

		private AttDialogAbstractImplementation _implementation;

		public AppDataConsentDialog(ViewConfig dataConsentView, ViewConfig dataConsentAttInfoView)
		{
		}

		public Task Show()
		{
			return null;
		}

		public bool NeedsToBeShown()
		{
			return false;
		}
	}
}
