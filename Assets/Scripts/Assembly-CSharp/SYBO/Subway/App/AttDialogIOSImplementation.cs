using System.Threading.Tasks;
using SYBO.Components.UI;

namespace SYBO.Subway.App
{
	internal class AttDialogIOSImplementation : AttDialogAbstractImplementation
	{
		private ViewConfig _viewConfig;

		private TaskCompletionSource<bool> _completion;

		public AttDialogIOSImplementation(ViewConfig viewConfig)
		{
		}

		public override bool NeedsToBeShown()
		{
			return false;
		}

		public override Task Show()
		{
			return null;
		}

		private void OnConsentProvided()
		{
		}
	}
}
