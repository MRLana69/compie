using System.Collections.Generic;
using System.Threading.Tasks;
using SYBO.Common;
using SYBO.Components.UI;
using SYBO.Core.Logging;
using UnityEngine;

namespace SYBO.Subway.Bootstraps
{
	[EasyScriptableObject]
	public class AgeConsentSequenceBootstrapItemAsync : BootstrapItemAsync
	{
		private const string MenuName = "AgeConsentSequenceBootstrapItemAsync";

		[SerializeField]
		private ViewConfig _ageConsentBackgroundView;

		[SerializeField]
		private List<AgeConsentStepBootstrapItemAsync> _bootstrapItems;

		public override void Initialize(Log logger)
		{
		}

		protected override Task RefreshImplementation()
		{
			return null;
		}
	}
}
