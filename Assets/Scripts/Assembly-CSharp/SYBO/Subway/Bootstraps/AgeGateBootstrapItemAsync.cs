using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class AgeGateBootstrapItemAsync : AgeConsentStepBootstrapItemAsync
	{
		private const string MenuName = "AgeGateBootstrapItemAsync";

		[SerializeField]
		private ViewConfig _ageGateView;

		private TaskCompletionSource<bool> _completion;

		protected override Task RefreshImplementation()
		{
			return null;
		}

		public override bool NeedsToBeShown()
		{
			return false;
		}

		private void OnAgeProvided()
		{
		}
	}
}
