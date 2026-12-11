using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class DataHandlingBootstrapItemAsync : AgeConsentStepBootstrapItemAsync
	{
		private const string MenuName = "DataHandlingBootstrapItemAsync";

		[SerializeField]
		private ViewConfig _dataHandlingView;

		[SerializeField]
		private DataConsentBootstrapItemAsync _dataConsentStep;

		private TaskCompletionSource<bool> _completion;

		protected override Task RefreshImplementation()
		{
			return null;
		}

		public override bool NeedsToBeShown()
		{
			return false;
		}

		private void OnInformationSeen()
		{
		}
	}
}
