using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Components.UI;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class DataConsentBootstrapItemAsync : AgeConsentStepBootstrapItemAsync
	{
		[SerializeField]
		private ViewConfig _dataConsentView;

		[SerializeField]
		private ViewConfig _dataConsentAttInfoView;

		private const string MenuName = "ATTBootstrapItemAsync";

		protected override Task RefreshImplementation()
		{
			return null;
		}

		public override bool NeedsToBeShown()
		{
			return false;
		}
	}
}
